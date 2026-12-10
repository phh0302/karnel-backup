namespace KarnelTravelGuide.Models.Entities;

/// <summary>
/// A request from the owner of a hotel, restaurant or resort to be listed on the site
/// ("List your business" page). It stays Pending until an admin approves it (the place is
/// then created and PlaceId points to it) or rejects it.
/// Maps to table dbo.BusinessListings (Database/07_business_listings.sql).
/// </summary>
public class BusinessListing
{
    /// <summary>Kinds of business that can be listed; must match the CHECK constraint in SQL.</summary>
    public static readonly string[] PlaceTypes = { "Hotel", "Restaurant", "Resort" };

    /// <summary>Statuses; must match the CHECK constraint in SQL.</summary>
    public static readonly string[] Statuses = { "Pending", "Approved", "Rejected" };

    /// <summary>Separator between the URLs in PhotoUrls.</summary>
    public const char PhotoSeparator = '|';

    public int ListingId { get; set; }
    public string PlaceType { get; set; } = "";
    public int LocationId { get; set; }
    public string Name { get; set; } = "";
    public string Address { get; set; } = "";
    public string Phone { get; set; } = "";
    public byte? Stars { get; set; }
    public string? Cuisine { get; set; }
    public byte? PriceLevel { get; set; }
    public string? OpenHours { get; set; }
    public string? Facilities { get; set; }
    public decimal Price { get; set; }
    public int Capacity { get; set; }
    public string Description { get; set; } = "";
    public string? PhotoUrls { get; set; }
    public string OwnerName { get; set; } = "";
    public string OwnerEmail { get; set; } = "";
    public string OwnerPhone { get; set; } = "";
    public string Status { get; set; } = "Pending";
    public string? AdminNote { get; set; }
    public int? PlaceId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ReviewedAt { get; set; }

    public Location? Location { get; set; }

    /// <summary>The uploaded photos as a list (first = main photo).</summary>
    public List<string> Photos =>
        string.IsNullOrEmpty(PhotoUrls)
            ? new List<string>()
            : PhotoUrls.Split(PhotoSeparator, StringSplitOptions.RemoveEmptyEntries).ToList();

    /// <summary>What the price means for this kind of business.</summary>
    public string PriceLabel => PlaceType == "Restaurant" ? "Average price per person" : "Price per night";

    /// <summary>What the capacity counts for this kind of business.</summary>
    public string CapacityLabel => PlaceType switch
    {
        "Hotel" => "Rooms",
        "Restaurant" => "Seats",
        _ => "Villas / units"
    };
}
