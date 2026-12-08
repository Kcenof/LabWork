using BiblioCitation.Data.Models;
using Microsoft.AspNetCore.Identity;

namespace BiblioCitation.Data;

public class ApplicationUser : IdentityUser
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Institution { get; set; }

    public ICollection<Publication> Publications { get; set; } = new List<Publication>();
    public ICollection<BibliographyCollection> BibliographyCollections { get; set; } = new List<BibliographyCollection>();
    public ICollection<Citation> Citations { get; set; } = new List<Citation>();
}   