using BiblioCitation.Data.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BiblioCitation.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Publication> Publications { get; set; } = default!;
    public DbSet<Citation> Citations { get; set; } = default!;
    public DbSet<BibliographyCollection> BibliographyCollections { get; set; } = default!;
}