using Condominio.Web.ViewModels;
using Condominio.Web.Models;
using Condominio.Web.Models.DTOs;
using Condominio.Web.Services.Utils;

namespace Condominio.Web.Services.Interfaces
{
    public interface IUserService
    {
        Task<Result<List<AppUser>>> GetAllAsync();
        Task<Result<AppUser?>> GetByIdAsync(int id);
        Task<Result> CreateAsync(UserFormViewModel user);
        Task<Result> UpdateAsync(UserFormViewModel user);
        Task<Result> DeleteAsync(int id);
        Task<Result<List<AppUser>>> GetPagedAsync(int page, int pageSize);
        Task<Result<int>> CountAsync();
        Task<Result<PagedResult<AppUser>>> GetFilteredAsync(UserFilterDto filter);
        Task<Result<AppUser?>> GetByUserNameAsync(string userName);
        Task<Result<List<AppUser>>> GetActiveAsync();
        Task<Result<AppUser?>> GetProfileAsync(string username);
        Task<Result<AppUser?>> GetByEmailAsync(string email);
        Task<Result<AppUser?>> GetByGoogleIdAsync(string googleId);
        Task<Result<AppUser?>> GetByUserIdAsync(int userId);
    }
}
