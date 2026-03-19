using ContractorFinder.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ContractorFinder.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Contractor> Contractors => Set<Contractor>();
    public DbSet<SearchHistory> SearchHistories => Set<SearchHistory>();
    public DbSet<ContractorReview> ContractorReviews => Set<ContractorReview>();
}
