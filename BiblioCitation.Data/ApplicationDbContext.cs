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
    public DbSet<Tag> Tags { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // 1:N — ApplicationUser -> Publications
        builder.Entity<Publication>()
            .HasOne(p => p.User)
            .WithMany(u => u.Publications)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        // 1:N — ApplicationUser -> BibliographyCollections
        builder.Entity<BibliographyCollection>()
            .HasOne(bc => bc.User)
            .WithMany(u => u.BibliographyCollections)
            .HasForeignKey(bc => bc.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // 1:N — Publication -> Citations
        builder.Entity<Citation>()
            .HasOne(c => c.Publication)
            .WithMany(p => p.Citations)
            .HasForeignKey(c => c.PublicationId)
            .OnDelete(DeleteBehavior.Cascade);

        // 1:N — ApplicationUser -> Citations (NoAction, чтобы избежать multiple cascade paths в SQL Server)
        builder.Entity<Citation>()
            .HasOne(c => c.User)
            .WithMany(u => u.Citations)
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        // M:N — Publication <-> BibliographyCollection
        builder.Entity<Publication>()
            .HasMany(p => p.BibliographyCollections)
            .WithMany(bc => bc.Publications)
            .UsingEntity(j => j.ToTable("PublicationBibliographyCollections"));

        // M:N — Publication <-> Tag
        builder.Entity<Publication>()
            .HasMany(p => p.Tags)
            .WithMany(t => t.Publications)
            .UsingEntity(j => j.ToTable("PublicationTags"));
    }
}