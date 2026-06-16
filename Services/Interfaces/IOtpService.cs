using Condominio.Web.Models;
using Condominio.Web.Services.Utils;

namespace Condominio.Web.Services.Interfaces
{
    public interface IOtpService
    {
        Task<Result<OtpCode>> GenerateOtpAsync(int userId);
        Task<Result> ValidateOtpAsync(string code, int userId);
    }
}
