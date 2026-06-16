using Condominio.Web.Data;
using Condominio.Web.Models;
using Condominio.Web.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Condominio.Web.Repositories
{
    public class ApartamentoRepository : IApartamentoRepository
    {
        private readonly AppDbContext _context;

        public ApartamentoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Apartamento>> GetActiveAsync()
        {
            return await _context.Apartamentos
                .AsNoTracking()
                .Where(a => a.IsActive)
                .OrderBy(a => a.Codigo)
                .ToListAsync();
        }

        public async Task<Apartamento?> GetByIdAsync(int id)
        {
            return await _context.Apartamentos
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.ApartamentoId == id);
        }
    }
}
