using Azure;
using System.ComponentModel.DataAnnotations;

namespace BiblioCitation.Data.Models;

public class Publication
{
    public int Id { get; set; }

    [Required]
    [StringLength(300)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(300)]
    public string Authors { get; set; } = string.Empty;

    public int? PublicationYear { get; set; }

    [StringLength(200)]
    public string? Publisher { get; set; }

    [StringLength(100)]
    public string? Doi { get; set; }

    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }

    public ICollection<Citation> Citations { get; set; } = new List<Citation>();
    public ICollection<BibliographyCollection> BibliographyCollections { get; set; } = new List<BibliographyCollection>();
    public ICollection<Tag> Tags { get; set; } = new List<Tag>();
}