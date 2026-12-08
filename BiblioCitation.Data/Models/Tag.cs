using System.ComponentModel.DataAnnotations;

namespace BiblioCitation.Data.Models;

public class Tag
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    public ICollection<Publication> Publications { get; set; } = new List<Publication>();
}