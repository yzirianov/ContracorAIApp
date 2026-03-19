using Microsoft.AspNetCore.Identity;

namespace ContractorFinder.Models;

public class ApplicationUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;
    public string Theme { get; set; } = "default";
    public string Language { get; set; } = "en";
}
