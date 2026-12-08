using System.ComponentModel.DataAnnotations;

namespace BiblioCitation.Data.Models;

public class Citation
{
    public int Id { get; set; }

    [Required]
    [StringLength(2000)]
    public string QuoteText { get; set; } = string.Empty;

    [StringLength(50)]
    public string? PageNumber { get; set; }

    [StringLength(50)]
    public string? CitationStyle { get; set; }

    public int PublicationId { get; set; }
    public Publication? Publication { get; set; }

    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }
}