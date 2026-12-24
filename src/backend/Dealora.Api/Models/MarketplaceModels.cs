using System.Text.Json;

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

public sealed class OfferDetails
{
 public string Subtitle { get; set; } = "";
 public string Highlights { get; set; } = "";
 public string AboutDeal { get; set; } = "";
 public string WhatsIncluded { get; set; } = "";
 public string WhatsExcluded { get; set; } = "";
 public string FinePrint { get; set; } = "";
 public string RedemptionInstructions { get; set; } = "";
 public string RedemptionType { get; set; } = "InStore";
 public string BookingRequired { get; set; } = "No";
 public string BookingUrl { get; set; } = "";
 public string BookingPhone { get; set; } = "";
 public string ValidDays { get; set; } = "All days";
 public string ValidHours { get; set; } = "";
 public string BlackoutDates { get; set; } = "";
 public string VoucherValidity { get; set; } = "";
 public string CancellationPolicy { get; set; } = "";
 public string RefundPolicy { get; set; } = "";
 public string AgeRestriction { get; set; } = "";
 public string GuestLimit { get; set; } = "";
 public string PurchaseLimit { get; set; } = "";
 public string TotalVoucherLimit { get; set; } = "";
 public string DailyCapacity { get; set; } = "";
 public string AdvanceNotice { get; set; } = "";
 public string ServiceDuration { get; set; } = "";
 public string LocationName { get; set; } = "";
 public string Address { get; set; } = "";
 public string Landmark { get; set; } = "";
 public string Pincode { get; set; } = "";
 public string GoogleMapsUrl { get; set; } = "";
 public string AdditionalLocations { get; set; } = "";
 public string GalleryImageUrls { get; set; } = "";
 public string OptionTiers { get; set; } = "";
 public string ProductSku { get; set; } = "";
 public string StockQuantity { get; set; } = "";
 public string ShippingDetails { get; set; } = "";
 public string SeoTitle { get; set; } = "";
 public string SeoDescription { get; set; } = "";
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
 public string DetailsJson { get; set; } = "{}";
 public bool IsFeatured { get; set; }
 public bool IsPublished { get; set; } = true;
 public string Status { get; set; } = "Published";
 public DateTimeOffset StartsAt { get; set; }
 public DateTimeOffset EndsAt { get; set; }
}
