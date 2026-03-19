using ContractorFinder.Data;
using ContractorFinder.Models;
using Microsoft.EntityFrameworkCore;

namespace ContractorFinder.Services;

public class ContractorSearchResult
{
    public Contractor Contractor { get; set; } = null!;
    public double DistanceKm { get; set; }
    public double AverageRating { get; set; }
    public int ReviewCount { get; set; }
}

public class ContractorService
{
    private readonly AppDbContext _db;
    private readonly YelpService _yelp;

    public ContractorService(AppDbContext db, YelpService yelp)
    {
        _db = db;
        _yelp = yelp;
    }

    public static readonly string[] ContractorTypes = new[]
    {
        "All Types",
        "Carpenter",
        "Electrician",
        "Flooring",
        "General Contractor",
        "HVAC",
        "Landscaper",
        "Masonry",
        "Painter",
        "Plumber",
        "Roofer"
    };

    public async Task<List<ContractorSearchResult>> SearchAsync(
        double latitude, double longitude,
        string contractorType,
        double radiusKm = 50)
    {
        if (_yelp.IsConfigured)
            return await SearchYelpAsync(latitude, longitude, contractorType, radiusKm);

        var query = _db.Contractors.AsNoTracking();

        if (!string.IsNullOrEmpty(contractorType) && contractorType != "All Types")
            query = query.Where(c => c.ContractorType == contractorType);

        var contractors = await query.ToListAsync();

        var results = contractors
            .Select(c => new ContractorSearchResult
            {
                Contractor = c,
                DistanceKm = Haversine(latitude, longitude, c.Latitude, c.Longitude)
            })
            .Where(r => r.DistanceKm <= radiusKm)
            .OrderBy(r => r.DistanceKm)
            .ToList();

        // Load rating summaries in one query
        var ids = results.Select(r => r.Contractor.Id).ToList();
        var ratings = await _db.ContractorReviews
            .AsNoTracking()
            .Where(r => ids.Contains(r.ContractorId))
            .GroupBy(r => r.ContractorId)
            .Select(g => new { ContractorId = g.Key, Avg = g.Average(r => r.Rating), Count = g.Count() })
            .ToListAsync();

        var ratingMap = ratings.ToDictionary(r => r.ContractorId);
        foreach (var result in results)
        {
            if (ratingMap.TryGetValue(result.Contractor.Id, out var rating))
            {
                result.AverageRating = rating.Avg;
                result.ReviewCount = rating.Count;
            }
        }

        return results;
    }

    public async Task<List<ContractorReview>> GetReviewsAsync(int contractorId)
    {
        return await _db.ContractorReviews
            .AsNoTracking()
            .Include(r => r.User)
            .Where(r => r.ContractorId == contractorId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<ContractorReview?> GetUserReviewAsync(int contractorId, string userId)
    {
        return await _db.ContractorReviews
            .FirstOrDefaultAsync(r => r.ContractorId == contractorId && r.UserId == userId);
    }

    public async Task SaveReviewAsync(int contractorId, string userId, string displayName, int rating, string comment)
    {
        var existing = await _db.ContractorReviews
            .FirstOrDefaultAsync(r => r.ContractorId == contractorId && r.UserId == userId);

        if (existing != null)
        {
            existing.Rating = rating;
            existing.Comment = comment;
            existing.CreatedAt = DateTime.UtcNow;
        }
        else
        {
            _db.ContractorReviews.Add(new ContractorReview
            {
                ContractorId = contractorId,
                UserId = userId,
                Rating = rating,
                Comment = comment,
                CreatedAt = DateTime.UtcNow
            });
        }

        await _db.SaveChangesAsync();
    }

    private async Task<List<ContractorSearchResult>> SearchYelpAsync(
        double latitude, double longitude, string contractorType, double radiusKm)
    {
        var category = YelpService.MapTypeToCategory(contractorType);
        var radiusMeters = (int)Math.Min(radiusKm * 1000, 40000);

        var businesses = await _yelp.SearchAsync(latitude, longitude, category, radiusMeters);

        // Filter out entries with no coordinates
        businesses = businesses
            .Where(b => b.Coordinates.Latitude != 0 || b.Coordinates.Longitude != 0)
            .ToList();

        if (businesses.Count == 0) return [];

        // Load existing contractors by YelpBusinessId in one query
        var yelpIds = businesses.Select(b => b.Id).ToList();
        var existingMap = await _db.Contractors
            .Where(c => c.YelpBusinessId != null && yelpIds.Contains(c.YelpBusinessId))
            .ToDictionaryAsync(c => c.YelpBusinessId!);

        var pairs = new List<(ContractorFinder.Models.Contractor Contractor, double DistanceKm)>();

        foreach (var biz in businesses)
        {
            var distKm = Haversine(latitude, longitude, biz.Coordinates.Latitude, biz.Coordinates.Longitude);
            if (distKm > radiusKm) continue;

            var type = contractorType == "All Types"
                ? YelpService.MapCategoryToType(biz.Categories)
                : contractorType;

            ContractorFinder.Models.Contractor contractor;
            if (existingMap.TryGetValue(biz.Id, out var found))
            {
                // Update mutable fields
                found.Name = biz.Name ?? "";
                found.Address = biz.Location.Address1 ?? "";
                found.City = biz.Location.City ?? "";
                found.StateProvince = biz.Location.State ?? "";
                found.PostalCode = biz.Location.ZipCode ?? "";
                found.Phone = biz.DisplayPhone ?? "";
                found.Latitude = biz.Coordinates.Latitude;
                found.Longitude = biz.Coordinates.Longitude;
                found.YelpRating = biz.Rating;
                found.YelpReviewCount = biz.ReviewCount;
                found.YelpUrl = biz.Url ?? "";
                contractor = found;
            }
            else
            {
                contractor = new ContractorFinder.Models.Contractor
                {
                    YelpBusinessId = biz.Id,
                    Name = biz.Name ?? "",
                    ContractorType = type,
                    Address = biz.Location.Address1 ?? "",
                    City = biz.Location.City ?? "",
                    StateProvince = biz.Location.State ?? "",
                    PostalCode = biz.Location.ZipCode ?? "",
                    Phone = biz.DisplayPhone ?? "",
                    Latitude = biz.Coordinates.Latitude,
                    Longitude = biz.Coordinates.Longitude,
                    YelpRating = biz.Rating,
                    YelpReviewCount = biz.ReviewCount,
                    YelpUrl = biz.Url ?? ""
                };
                _db.Contractors.Add(contractor);
            }
            pairs.Add((contractor, distKm));
        }

        await _db.SaveChangesAsync(); // assigns Ids to new contractors

        var results = pairs
            .OrderBy(p => p.DistanceKm)
            .Select(p => new ContractorSearchResult
            {
                Contractor = p.Contractor,
                DistanceKm = p.DistanceKm,
                AverageRating = p.Contractor.YelpRating,
                ReviewCount = p.Contractor.YelpReviewCount
            })
            .ToList();

        // Override with our own review ratings where available
        var ids = results.Select(r => r.Contractor.Id).ToList();
        var ratings = await _db.ContractorReviews
            .AsNoTracking()
            .Where(r => ids.Contains(r.ContractorId))
            .GroupBy(r => r.ContractorId)
            .Select(g => new { ContractorId = g.Key, Avg = g.Average(r => r.Rating), Count = g.Count() })
            .ToListAsync();

        var ratingMap = ratings.ToDictionary(r => r.ContractorId);
        foreach (var result in results)
            if (ratingMap.TryGetValue(result.Contractor.Id, out var rating))
            {
                result.AverageRating = rating.Avg;
                result.ReviewCount = rating.Count;
            }

        return results;
    }

    private static double Haversine(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371;
        var dLat = ToRad(lat2 - lat1);
        var dLon = ToRad(lon2 - lon1);
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(ToRad(lat1)) * Math.Cos(ToRad(lat2)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return R * c;
    }

    private static double ToRad(double deg) => deg * Math.PI / 180;
}
