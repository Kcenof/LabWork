using Microsoft.AspNetCore.Identity;

namespace BiblioCitation.Data;

public class ApplicationUser : IdentityUser
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Institution { get; set; }
}