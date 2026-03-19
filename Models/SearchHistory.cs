namespace ContractorFinder.Models;

public class SearchHistory
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
    public string PostalCode { get; set; } = string.Empty;
    public string ContractorType { get; set; } = string.Empty;
    public int ResultCount { get; set; }
    public DateTime SearchedAt { get; set; } = DateTime.UtcNow;
}
