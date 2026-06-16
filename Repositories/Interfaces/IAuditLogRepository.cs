using Condominio.Web.Models;
using Condominio.Web.Models.DTOs;

namespace Condominio.Web.Repositories.Interfaces
{
    public interface IAuditLogRepository
    {
        Task<List<AuditLog>> GetAllAsync();
        Task<AuditLog?> GetByIdAsync(int id);
        Task<List<AuditLog>> GetByEntityAsync(string entityName);
        Task<(List<AuditLog> Logs, int TotalCount)> GetFilteredAsync(AuditLogFilterDto filter);
        Task<int> PurgeAllAsync();
    }
}
