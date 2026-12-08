using BiblioCitation.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace BiblioCitation.Data.Repositories;

public class BiblioRepository : Repository<Publication>, IBiblioRepository
{
    public BiblioRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<ApplicationUser?> GetUserByEmailAsync(string email)
    {
        return await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<IEnumerable<Publication>> GetPublicationsWithCitationsAsync()
    {
        return await _context.Publications
            .AsNoTracking()
            .Include(p => p.Citations)
            .ToListAsync();
    }
}