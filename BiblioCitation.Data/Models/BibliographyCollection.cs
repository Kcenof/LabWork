using System.ComponentModel.DataAnnotations;

namespace BiblioCitation.Data.Models;

public class BibliographyCollection
{
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }

    public ICollection<Publication> Publications { get; set; } = new List<Publication>();
}