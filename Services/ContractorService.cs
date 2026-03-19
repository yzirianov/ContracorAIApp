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

    public ContractorService(AppDbContext db)
    {
        _db = db;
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
