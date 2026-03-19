using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace ContractorFinder.Services;

public class GeocodingResult
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string DisplayName { get; set; } = string.Empty;
}

public class GeocodingService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<GeocodingService> _logger;

    public GeocodingService(HttpClient httpClient, ILogger<GeocodingService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<GeocodingResult?> GeocodePostalCodeAsync(string postalCode)
    {
        postalCode = postalCode.Trim().ToUpper().Replace(" ", "");

        // Canadian postal codes: A1A1A1 pattern
        bool isCanadian = Regex.IsMatch(postalCode, @"^[A-Z]\d[A-Z]\d[A-Z]\d$")
                       || Regex.IsMatch(postalCode, @"^[A-Z]\d[A-Z]$");

        // zippopotam.us uses FSA (first 3 chars) for Canada
        string country = isCanadian ? "ca" : "us";
        string queryCode = isCanadian ? postalCode[..3] : postalCode;

        var url = $"https://api.zippopotam.us/{country}/{queryCode}";

        try
        {
            var response = await _httpClient.GetFromJsonAsync<ZippopotamResponse>(url);

            if (response?.Places == null || response.Places.Length == 0)
                return null;

            var place = response.Places[0];
            return new GeocodingResult
            {
                Latitude = double.Parse(place.Latitude, System.Globalization.CultureInfo.InvariantCulture),
                Longitude = double.Parse(place.Longitude, System.Globalization.CultureInfo.InvariantCulture),
                DisplayName = $"{place.PlaceName}, {place.State}"
            };
        }
        catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            _logger.LogWarning("Postal code not found: {PostalCode}", postalCode);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Geocoding failed for {PostalCode}", postalCode);
            return null;
        }
    }

    private class ZippopotamResponse
    {
        [JsonPropertyName("places")]
        public ZippopotamPlace[]? Places { get; set; }
    }

    private class ZippopotamPlace
    {
        [JsonPropertyName("place name")]
        public string PlaceName { get; set; } = string.Empty;

        [JsonPropertyName("latitude")]
        public string Latitude { get; set; } = string.Empty;

        [JsonPropertyName("longitude")]
        public string Longitude { get; set; } = string.Empty;

        [JsonPropertyName("state")]
        public string State { get; set; } = string.Empty;
    }
}
