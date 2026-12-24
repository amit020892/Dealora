using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using Dealora.Api.Data;
using Dealora.Api.Models;
using Dealora.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace Dealora.Api.Endpoints;

public static class VendorOnboardingEndpoints
{
    public static IEndpointRouteBuilder MapVendorOnboardingEndpoints(this IEndpointRouteBuilder app)
    {
        var admin = app.MapGroup("/api/v1/admin/vendor-onboarding").RequireAuthorization("AdminOnly");
        admin.MapPost("/invitations", async (InviteVendorRequest request, HttpContext context, DealoraDbContext db, IDealoraEmailSender email, IConfiguration config) =>
        {
            var address = (request.Email ?? "").Trim().ToLowerInvariant();
            try { _ = new MailAddress(address); } catch { return Results.ValidationProblem(new Dictionary<string,string[]> { ["email"] = ["Enter a valid vendor email address."] }); }
            if (await db.Vendors.AnyAsync(x => x.Email == address) || await db.VendorApplications.AnyAsync(x => x.Email == address && x.Status != "Rejected"))
                return Results.Conflict(new { message = "An account or active application already exists for this email." });
            var rawToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
            var invite = new VendorInvitation { Email = address, TokenHash = VendorApplicationProcessor.HashToken(rawToken), InvitedBy = context.User.Identity?.Name ?? "Dealora Admin", ExpiresAt = DateTimeOffset.UtcNow.AddDays(7) };
            db.VendorInvitations.Add(invite);
            await db.SaveChangesAsync();
            var portal = config["PortalUrls:Partner"] ?? "http://localhost:4400";
            var link = $"{portal.TrimEnd('/')}/?invite={Uri.EscapeDataString(rawToken)}&email={Uri.EscapeDataString(address)}";
            try
            {
                await email.SendAsync(address, "You're invited to join Dealora as a vendor", $"<h2>Join the Dealora partner network</h2><p>You have been invited to register your business on Dealora.</p><p><a href=\"{link}\">Complete vendor registration</a></p><p>This invitation expires in 7 days and can only be used once.</p>");
            }
            catch
            {
                db.VendorInvitations.Remove(invite);
                await db.SaveChangesAsync();
                return Results.Problem("The invitation email could not be sent. Check the configured email service and try again.", statusCode: 503);
            }
            return Results.Accepted(value: new { message = "Vendor invitation sent.", expiresAt = invite.ExpiresAt });
        });

        admin.MapGet("/applications", async (DealoraDbContext db) => Results.Ok(await db.VendorApplications
            .AsNoTracking().Where(x => x.Status == "AwaitingAdminApproval" || x.Status == "ValidationFailed")
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new { x.Id, x.BusinessName, x.ContactName, x.Email, x.Phone, x.City, x.Status, x.ValidationNotes, x.CreatedAt, x.ValidatedAt })
            .ToListAsync()));

        admin.MapPost("/approve", async (ApproveVendorRequest request, DealoraDbContext db) =>
        {
            var tokenHash = VendorApplicationProcessor.HashToken(request.ApprovalToken ?? "");
            var application = await db.VendorApplications.SingleOrDefaultAsync(x => x.ApprovalTokenHash == tokenHash && x.Status == "AwaitingAdminApproval");
            if (application is null) return Results.NotFound(new { message = "Approval link is invalid, expired or already used." });
            if (await db.Vendors.AnyAsync(x => x.Email == application.Email)) return Results.Conflict(new { message = "A vendor account already exists for this email." });
            var vendor = new Vendor { BusinessName = application.BusinessName, ContactName = application.ContactName, Email = application.Email, Phone = application.Phone, City = application.City, PasswordHash = application.PasswordHash, Status = "Approved" };
            db.Vendors.Add(vendor);
            application.Status = "Approved";
            application.ReviewedAt = DateTimeOffset.UtcNow;
            application.ApprovalTokenHash = "";
            await db.SaveChangesAsync();
            return Results.Ok(new { message = "Vendor approved. The account is now eligible for vendor access.", vendorId = vendor.Id });
        });

        admin.MapPost("/reject", async (RejectVendorRequest request, DealoraDbContext db) =>
        {
            var tokenHash = VendorApplicationProcessor.HashToken(request.ApprovalToken ?? "");
            var application = await db.VendorApplications.SingleOrDefaultAsync(x => x.ApprovalTokenHash == tokenHash && x.Status == "AwaitingAdminApproval");
            if (application is null) return Results.NotFound(new { message = "Approval link is invalid, expired or already used." });
            application.Status = "Rejected";
            application.ReviewedAt = DateTimeOffset.UtcNow;
            application.ApprovalTokenHash = "";
            await db.SaveChangesAsync();
            return Results.Ok(new { message = "Vendor application rejected." });
        });

        app.MapPost("/api/v1/vendor-onboarding/register", async (RegisterVendorRequest request, DealoraDbContext db) =>
        {
            if (string.IsNullOrWhiteSpace(request.InvitationToken) || string.IsNullOrEmpty(request.Password) || request.Password.Length < 12)
                return Results.ValidationProblem(new Dictionary<string,string[]> { ["registration"] = ["A valid invitation and a password of at least 12 characters are required."] });
            var email = (request.Email ?? "").Trim().ToLowerInvariant();
            var hash = VendorApplicationProcessor.HashToken(request.InvitationToken);
            var invitation = await db.VendorInvitations.SingleOrDefaultAsync(x => x.TokenHash == hash && x.Email == email && x.ConsumedAt == null && x.ExpiresAt > DateTimeOffset.UtcNow);
            if (invitation is null) return Results.BadRequest(new { message = "This invitation is invalid, expired, already used, or does not match the invited email." });
            if (await db.Vendors.AnyAsync(x => x.Email == email) || await db.VendorApplications.AnyAsync(x => x.Email == email && x.Status != "Rejected"))
                return Results.Conflict(new { message = "An account or registration already exists for this email." });
            if (string.IsNullOrWhiteSpace(request.BusinessName) || string.IsNullOrWhiteSpace(request.ContactName) || string.IsNullOrWhiteSpace(request.Phone) || string.IsNullOrWhiteSpace(request.City))
                return Results.ValidationProblem(new Dictionary<string,string[]> { ["details"] = ["Business name, contact name, phone and city are required."] });
            var salt = RandomNumberGenerator.GetBytes(16);
            var passwordHash = Convert.ToBase64String(salt) + "." + Convert.ToBase64String(Rfc2898DeriveBytes.Pbkdf2(request.Password, salt, 210000, HashAlgorithmName.SHA256, 32));
            var application = new VendorApplication { BusinessName = request.BusinessName.Trim(), ContactName = request.ContactName.Trim(), Email = email, Phone = request.Phone.Trim(), City = request.City.Trim(), PasswordHash = passwordHash };
            invitation.ConsumedAt = DateTimeOffset.UtcNow;
            db.VendorApplications.Add(application);
            await db.SaveChangesAsync();
            return Results.Accepted(value: new { message = "Your registration has been submitted and is awaiting approval.", status = "PendingValidation" });
        });
        return app;
    }
}

public sealed record InviteVendorRequest(string? Email);
public sealed record RegisterVendorRequest(string? InvitationToken, string? BusinessName, string? ContactName, string? Email, string? Phone, string? City, string? Password);
public sealed record ApproveVendorRequest(string? ApprovalToken);
public sealed record RejectVendorRequest(string? ApprovalToken);
