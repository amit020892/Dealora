namespace Dealora.Api.Models;

public sealed class VendorInvitation
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Email { get; set; }
    public required string TokenHash { get; set; }
    public required string InvitedBy { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset? ConsumedAt { get; set; }
}

public sealed class VendorApplication
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string BusinessName { get; set; }
    public required string ContactName { get; set; }
    public required string Email { get; set; }
    public required string Phone { get; set; }
    public required string City { get; set; }
    public required string PasswordHash { get; set; }
    public string Status { get; set; } = "PendingValidation";
    public string ValidationNotes { get; set; } = "";
    public string ApprovalTokenHash { get; set; } = "";
    public DateTimeOffset? ApprovalTokenExpiresAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ValidatedAt { get; set; }
    public DateTimeOffset? ReviewedAt { get; set; }
}
