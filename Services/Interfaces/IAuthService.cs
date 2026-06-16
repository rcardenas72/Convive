using Condominio.Web.Models;
using Condominio.Web.Services.Utils;

namespace Condominio.Web.Services.Interfaces
{
    public interface IAuthService
    {
        Task<Result<AppUser>> ValidateOtpAsync(string code, int userId);
        Task<Result<AppUser>> ValidateGoogleLoginAsync(string googleId, string email);
        Task<Result<AppUser>> ValidatePinAsync(int userId, string pin);
        Task<Result> SetPinAsync(int userId, string newPin, string? currentPin = null);
        Task<Result> ValidatePinAttemptAsync(int userId);
        Task RegisterFailedPinAttemptAsync(int userId);
        Task<bool> IsPinBlockedAsync(int userId);
        string GenerateDeviceTokenValue();
        Task<Result> RegisterLoginAsync(AppUser user, HttpContext httpContext, bool isGoogleLogin = false);
    }
}
