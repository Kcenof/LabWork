using BiblioCitation.Data.Models;

namespace BiblioCitation.Data.Repositories;

public interface IBiblioRepository : IRepository<Publication>
{
    Task<ApplicationUser?> GetUserByEmailAsync(string email);
    Task<IEnumerable<Publication>> GetPublicationsWithCitationsAsync();
}