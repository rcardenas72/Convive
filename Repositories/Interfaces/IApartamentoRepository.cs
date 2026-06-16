using Condominio.Web.Models;

namespace Condominio.Web.Repositories.Interfaces
{
    public interface IApartamentoRepository
    {
        Task<List<Apartamento>> GetActiveAsync();
        Task<Apartamento?> GetByIdAsync(int id);
    }
}
