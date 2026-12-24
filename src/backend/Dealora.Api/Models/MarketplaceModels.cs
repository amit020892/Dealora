namespace Dealora.Api.Models;
public sealed class Category
{
 public Guid Id { get; set; } = Guid.NewGuid();
 public required string Name { get; set; }
 public required string Slug { get; set; }
 public string Description { get; set; } = "";
 public string Icon { get; set; } = "tag";
 public int DisplayOrder { get; set; }
 public bool IsActive { get; set; } = true;
 public ICollection<Offer> Offers { get; set; } = new List<Offer>();
}
public sealed class Offer
{
 public Guid Id { get; set; } = Guid.NewGuid();
 public required string Title { get; set; }
 public required string Description { get; set; }
 public required string MerchantName { get; set; }
 public Guid CategoryId { get; set; }
 public Category Category { get; set; } = null!;
 public Guid? VendorId { get; set; }
 public Vendor? Vendor { get; set; }
 public decimal Price { get; set; }
 public decimal OriginalPrice { get; set; }
 public int DiscountPercent { get; set; }
 public string ImageUrl { get; set; } = "";
 public bool IsFeatured { get; set; }
 public bool IsPublished { get; set; } = true;
 public string Status { get; set; } = "Published";
 public DateTimeOffset StartsAt { get; set; }
 public DateTimeOffset EndsAt { get; set; }
}
