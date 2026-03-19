namespace ContractorFinder.Models;

public class Contractor
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ContractorType { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string StateProvince { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    // Yelp data (null for seeded/local contractors)
    public string? YelpBusinessId { get; set; }
    public double YelpRating { get; set; }
    public int YelpReviewCount { get; set; }
    public string YelpUrl { get; set; } = string.Empty;
}
