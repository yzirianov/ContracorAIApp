using System.Net.Http.Headers;
using System.Text.Json.Serialization;

namespace ContractorFinder.Services;

public class YelpService
{
    private readonly HttpClient _http;
    public bool IsConfigured { get; }

    public YelpService(HttpClient http, IConfiguration config)
    {
        _http = http;
        var key = config["Yelp:ApiKey"];
        IsConfigured = !string.IsNullOrWhiteSpace(key) && key != "YOUR_YELP_API_KEY_HERE";
        if (IsConfigured)
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", key);
    }

    public async Task<List<YelpBusiness>> SearchAsync(double lat, double lon, string category, int radiusMeters)
    {
        if (!IsConfigured) return [];
        try
        {
            var url = $"businesses/search?latitude={lat}&longitude={lon}" +
                      $"&categories={Uri.EscapeDataString(category)}" +
                      $"&radius={Math.Min(radiusMeters, 40000)}&limit=50&sort_by=distance";
            var result = await _http.GetFromJsonAsync<YelpSearchResponse>(url);
            return result?.Businesses ?? [];
        }
        catch { return []; }
    }

    public static string MapTypeToCategory(string contractorType) => contractorType switch
    {
        "Carpenter"          => "carpentry",
        "Electrician"        => "electricians",
        "Flooring"           => "flooring",
        "General Contractor" => "contractors",
        "HVAC"               => "hvac",
        "Landscaper"         => "landscaping",
        "Masonry"            => "masonry",
        "Painter"            => "painters",
        "Plumber"            => "plumbing",
        "Roofer"             => "roofing",
        _                    => "homeservices"
    };

    public static string MapCategoryToType(List<YelpCategory> categories)
    {
        foreach (var cat in categories)
        {
            var mapped = cat.Alias switch
            {
                "carpentry" or "carpenters"             => "Carpenter",
                "electricians" or "electrical"          => "Electrician",
                "flooring"                              => "Flooring",
                "contractors" or "generalcontractors"   => "General Contractor",
                "hvac" or "heating_air"                 => "HVAC",
                "landscaping" or "landscapearchitects"  => "Landscaper",
                "masonry" or "masonryconcretedriveways" => "Masonry",
                "painters" or "paintingrestoration"     => "Painter",
                "plumbing" or "plumbers"                => "Plumber",
                "roofing"                               => "Roofer",
                _ => null
            };
            if (mapped != null) return mapped;
        }
        return "General Contractor";
    }
}

// ── DTOs ─────────────────────────────────────────────────────────────────────

public class YelpSearchResponse
{
    [JsonPropertyName("businesses")]
    public List<YelpBusiness> Businesses { get; set; } = [];
}

public class YelpBusiness
{
    [JsonPropertyName("id")]          public string Id { get; set; } = "";
    [JsonPropertyName("name")]        public string Name { get; set; } = "";
    [JsonPropertyName("rating")]      public double Rating { get; set; }
    [JsonPropertyName("review_count")]public int ReviewCount { get; set; }
    [JsonPropertyName("coordinates")] public YelpCoordinates Coordinates { get; set; } = new();
    [JsonPropertyName("location")]    public YelpLocation Location { get; set; } = new();
    [JsonPropertyName("display_phone")]public string DisplayPhone { get; set; } = "";
    [JsonPropertyName("distance")]    public double Distance { get; set; }
    [JsonPropertyName("url")]         public string Url { get; set; } = "";
    [JsonPropertyName("categories")]  public List<YelpCategory> Categories { get; set; } = [];
}

public class YelpCoordinates
{
    [JsonPropertyName("latitude")]  public double Latitude { get; set; }
    [JsonPropertyName("longitude")] public double Longitude { get; set; }
}

public class YelpLocation
{
    [JsonPropertyName("address1")] public string Address1 { get; set; } = "";
    [JsonPropertyName("city")]     public string City { get; set; } = "";
    [JsonPropertyName("state")]    public string State { get; set; } = "";
    [JsonPropertyName("zip_code")] public string ZipCode { get; set; } = "";
}

public class YelpCategory
{
    [JsonPropertyName("alias")] public string Alias { get; set; } = "";
    [JsonPropertyName("title")] public string Title { get; set; } = "";
}
