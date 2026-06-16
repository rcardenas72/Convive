using Condominio.Web.Models;
using Condominio.Web.Models.DTOs;
using Condominio.Web.Services.Utils;

namespace Condominio.Web.Services.Interfaces
{
    public interface IAuditLogService
    {
        Task<Result<List<AuditLog>>> GetAllAsync();
        Task<Result<AuditLog?>> GetByIdAsync(int id);
        Task<Result<PagedResult<AuditLog>>> GetFilteredAsync(AuditLogFilterDto filter);
        Task<Result<int>> PurgeAllAsync();
    }
}
