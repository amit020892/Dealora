using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using Dealora.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Dealora.Api.Services;

public interface IDealoraEmailSender
{
    Task SendAsync(string to, string subject, string htmlBody, CancellationToken cancellationToken = default);
}

public sealed class SmtpDealoraEmailSender(IConfiguration configuration) : IDealoraEmailSender
{
    public async Task SendAsync(string to, string subject, string htmlBody, CancellationToken cancellationToken = default)
    {
        var host = configuration["Email:SmtpHost"];
        var from = configuration["Email:From"];
        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(from))
            throw new InvalidOperationException("Email:SmtpHost and Email:From must be configured before sending email.");
        using var message = new MailMessage(from, to, subject, htmlBody) { IsBodyHtml = true };
        using var client = new SmtpClient(host, int.TryParse(configuration["Email:Port"], out var port) ? port : 587)
        {
            EnableSsl = !bool.TryParse(configuration["Email:UseSsl"], out var ssl) || ssl,
            Credentials = string.IsNullOrWhiteSpace(configuration["Email:Username"])
                ? CredentialCache.DefaultNetworkCredentials
                : new NetworkCredential(configuration["Email:Username"], configuration["Email:Password"])
        };
        cancellationToken.ThrowIfCancellationRequested();
        await client.SendMailAsync(message, cancellationToken);
    }
}

/// <summary>
/// Shared vendor-application batch processor used by the API-hosted development worker
/// and the Azure Functions timer trigger. The processing rules live in one place.
/// </summary>
public sealed class VendorApplicationBatchProcessor(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<VendorApplicationBatchProcessor> logger)
{
    public async Task ProcessBatchAsync(CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DealoraDbContext>();
        var email = scope.ServiceProvider.GetRequiredService<IDealoraEmailSender>();
        var items = await db.VendorApplications
            .Where(x => x.Status == "PendingValidation" || x.Status == "ValidatedAwaitingNotification")
            .Take(20).ToListAsync(ct);
        var approvedVendors = await db.Vendors.Where(x => x.ApprovalNotificationPending).Take(20).ToListAsync(ct);

        foreach (var vendor in approvedVendors)
        {
            try
            {
                var partnerUrl = configuration["PortalUrls:Partner"] ?? "http://localhost:4400";
                await email.SendAsync(vendor.Email, "Your Dealora vendor account is approved",
                    $"<h2>Welcome to Dealora</h2><p>Your vendor account for <b>{WebUtility.HtmlEncode(vendor.BusinessName)}</b> has been approved.</p><p>You can now sign in and create offers: <a href=\"{WebUtility.HtmlEncode(partnerUrl)}\">{WebUtility.HtmlEncode(partnerUrl)}</a></p>", ct);
                vendor.ApprovalNotificationPending = false;
                await db.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Could not send vendor approval notice for {VendorId}; it will be retried.", vendor.Id);
            }
        }

        foreach (var item in items)
        {
            if (item.Status == "PendingValidation")
            {
                var errors = new List<string>();
                if (item.BusinessName.Trim().Length < 2) errors.Add("Business name must contain at least 2 characters.");
                if (item.ContactName.Trim().Length < 2) errors.Add("Contact name must contain at least 2 characters.");
                try { _ = new MailAddress(item.Email); } catch { errors.Add("A valid email address is required."); }
                var digits = new string(item.Phone.Where(char.IsDigit).ToArray());
                if (digits.Length is < 10 or > 15) errors.Add("Phone number must contain 10 to 15 digits.");
                if (string.IsNullOrWhiteSpace(item.City)) errors.Add("Business city is required.");
                if (await db.Vendors.AnyAsync(x => x.Email == item.Email, ct)
                    || await db.VendorApplications.AnyAsync(x => x.Id != item.Id && x.Email == item.Email && x.Status != "Rejected", ct))
                    errors.Add("An account or application already exists for this email.");
                if (errors.Count > 0)
                {
                    item.Status = "ValidationFailed";
                    item.ValidationNotes = string.Join(" ", errors);
                    item.ValidatedAt = DateTimeOffset.UtcNow;
                    await db.SaveChangesAsync(ct);
                    continue;
                }
                item.Status = "ValidatedAwaitingNotification";
                item.ValidationNotes = "Automated checks passed: required fields, email format, phone length, city and duplicate-account checks.";
                item.ApprovalTokenHash = HashToken(Convert.ToHexString(RandomNumberGenerator.GetBytes(32)));
                item.ApprovalTokenExpiresAt = DateTimeOffset.UtcNow.AddHours(48);
                item.ValidatedAt = DateTimeOffset.UtcNow;
                await db.SaveChangesAsync(ct);
            }

            try
            {
                // Store only a one-way hash of the approval token in the database.
                // For retry-safe delivery, a fresh token is created immediately before each notification attempt.
                var rawToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
                item.ApprovalTokenHash = HashToken(rawToken);
                item.ApprovalTokenExpiresAt = DateTimeOffset.UtcNow.AddHours(48);
                await db.SaveChangesAsync(ct);
                var adminUrl = configuration["PortalUrls:Admin"] ?? "http://localhost:4300";
                var link = $"{adminUrl.TrimEnd('/')}/?approvalToken={Uri.EscapeDataString(rawToken)}&applicationId={item.Id}";
                var body = $"<h2>Vendor registration ready for review</h2><p><b>{WebUtility.HtmlEncode(item.BusinessName)}</b> ({WebUtility.HtmlEncode(item.Email)}) passed automated registration checks.</p><p><a href=\"{WebUtility.HtmlEncode(link)}\">Open the Admin Portal to review this application</a></p><p>Approval still requires an authenticated administrator.</p>";
                var adminTo = configuration["Email:AdminReviewTo"];
                if (string.IsNullOrWhiteSpace(adminTo)) adminTo = configuration["Email:From"];
                if (string.IsNullOrWhiteSpace(adminTo)) throw new InvalidOperationException("Email:AdminReviewTo or Email:From must be configured.");
                await email.SendAsync(adminTo, "Dealora vendor registration approval required", body, ct);
                item.Status = "AwaitingAdminApproval";
                await db.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Could not notify admin for vendor application {ApplicationId}; it will be retried.", item.Id);
            }
        }
    }

    public static string HashToken(string token) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}

/// <summary>
/// Local/development polling host. Production can set VendorProcessing:Mode=Functions
/// and run the same batch processor from the Azure Functions timer trigger instead.
/// </summary>
public sealed class VendorApplicationProcessor(
    VendorApplicationBatchProcessor batchProcessor,
    ILogger<VendorApplicationProcessor> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await batchProcessor.ProcessBatchAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Vendor application processing failed.");
            }

            try { await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken); }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
        }
    }
}
