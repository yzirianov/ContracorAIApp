namespace ContractorFinder.Models;

public class ContractorReview
{
    public int Id { get; set; }
    public int ContractorId { get; set; }
    public Contractor Contractor { get; set; } = null!;
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
