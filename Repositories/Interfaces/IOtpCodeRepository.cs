using Condominio.Web.Models;

namespace Condominio.Web.Repositories.Interfaces
{
    public interface IOtpCodeRepository
    {
        Task CreateAsync(OtpCode otpCode);
        Task<OtpCode?> GetValidOtpAsync(int userId); // El más reciente NO expirado y NO usado
        Task MarkAsUsedAsync(int otpId);
        Task InvalidateActiveOtpsAsync(int userId); // Marca IsUsed = true para OTPs activos del user
    }
}
