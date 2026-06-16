using Condominio.Web.Models;
using Condominio.Web.Services.Utils;
using Condominio.Web.ViewModels.Admin;

namespace Condominio.Web.Services.Interfaces
{
    public interface IPreRegisterService
    {
        Task<Result> PreRegisterAsync(PreRegisterViewModel model);
        Task<Result<List<AppUser>>> GetPreregisteredUsersAsync();
        Task<Result<List<Apartamento>>> GetActiveApartamentosAsync();
    }
}
