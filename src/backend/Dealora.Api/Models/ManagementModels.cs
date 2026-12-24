namespace Dealora.Api.Models;

public sealed class Agent
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string FullName { get; set; }
    public required string Email { get; set; }
    public string Phone { get; set; } = "";
    public string Region { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public ICollection<Vendor> Vendors { get; set; } = new List<Vendor>();
}

public sealed class Vendor
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string BusinessName { get; set; }
    public required string ContactName { get; set; }
    public required string Email { get; set; }
    public string Phone { get; set; } = "";
    public string City { get; set; } = "";
    public string Status { get; set; } = "Pending";
    public string PasswordHash { get; set; } = "";
    public bool ApprovalNotificationPending { get; set; }
    public Guid? AgentId { get; set; }
    public Agent? Agent { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public ICollection<Offer> Offers { get; set; } = new List<Offer>();
}
