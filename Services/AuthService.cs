using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Condominio.Web.Helpers;
using Condominio.Web.Models;
using Condominio.Web.Repositories.Interfaces;
using Condominio.Web.Services.Interfaces;
using Condominio.Web.Services.Utils;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Caching.Memory;

namespace Condominio.Web.Services
{
    public class AuthService : BaseService<AuthService>, IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IOtpCodeRepository _otpCodeRepository;
        private readonly IMemoryCache _cache;
        private readonly IHttpContextAccessor _httpContextAccessor;

        private const string PinBlockPrefix = "pin_block_";
        private const int MaxPinAttempts = 3;
        private const int PinBlockMinutes = 15;

        public AuthService(
            IUserRepository userRepository,
            IOtpCodeRepository otpCodeRepository,
            IMemoryCache cache,
            IHttpContextAccessor httpContextAccessor,
            ICurrentUserService currentUserService,
            ILogger<AuthService> logger)
            : base(logger, currentUserService)
        {
            _userRepository = userRepository;
            _otpCodeRepository = otpCodeRepository;
            _cache = cache;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<Result<AppUser>> ValidateOtpAsync(string code, int userId)
        {
            var otpResult = await _otpCodeRepository.GetValidOtpAsync(userId);
            if (otpResult == null)
                return Result<AppUser>.Failure("El código OTP ha expirado. Solicite uno nuevo al administrador.");

            var hash = ComputeSha256Hash(code);
            if (otpResult.Code != hash)
                return Result<AppUser>.Failure("Código OTP inválido.");

            await _otpCodeRepository.MarkAsUsedAsync(otpResult.OtpId);

            var user = await _userRepository.GetByIdWithRoleAsync(userId);
            if (user == null)
                return Result<AppUser>.Failure("Usuario no encontrado.");

            return Result<AppUser>.Success(user);
        }

        public async Task<Result<AppUser>> ValidateGoogleLoginAsync(string googleId, string email)
        {
            // Primero buscar por GoogleId
            var user = await _userRepository.GetByGoogleIdAsync(googleId);
            if (user != null)
                return Result<AppUser>.Success(user);

            // Si no, buscar por email (debe estar pre-registrado)
            user = await _userRepository.GetByEmailAsync(email);
            if (user == null)
                return Result<AppUser>.Failure("No tiene acceso al sistema. Contacte al administrador.");

            if (!user.IsActive)
                return Result<AppUser>.Failure("Su cuenta está inactiva. Contacte al administrador.");

            // Vincular GoogleId al usuario existente
            user.GoogleId = googleId;
            await _userRepository.UpdateAsync(user);

            return Result<AppUser>.Success(user);
        }

        public async Task<Result<AppUser>> ValidatePinAsync(int userId, string pin)
        {
            if (pin.Length != 4 || !pin.All(char.IsDigit))
                return Result<AppUser>.Failure("El PIN debe ser numérico de 4 dígitos.");

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return Result<AppUser>.Failure("Usuario no encontrado.");

            if (string.IsNullOrEmpty(user.PinHash))
                return Result<AppUser>.Failure("No ha configurado un PIN. Inicie sesión con OTP o Google primero.");

            if (!BCrypt.Net.BCrypt.Verify(pin, user.PinHash))
                return Result<AppUser>.Failure("PIN incorrecto.");

            return Result<AppUser>.Success(user);
        }

        public async Task<Result> SetPinAsync(int userId, string newPin, string? currentPin = null)
        {
            if (newPin.Length != 4 || !newPin.All(char.IsDigit))
                return Result.Failure("El PIN debe ser numérico de 4 dígitos.");

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return Result.Failure("Usuario no encontrado.");

            // Si ya tiene PIN, verificar el actual
            if (!string.IsNullOrEmpty(user.PinHash))
            {
                if (string.IsNullOrEmpty(currentPin))
                    return Result.Failure("Debe ingresar su PIN actual para cambiarlo.");

                if (!BCrypt.Net.BCrypt.Verify(currentPin, user.PinHash))
                    return Result.Failure("El PIN actual no es correcto.");
            }

            user.PinHash = BCrypt.Net.BCrypt.HashPassword(newPin);
            user.PinEnabled = true;
            user.MustChangePin = false;
            await _userRepository.UpdateAsync(user);

            LogInfo($"PIN configurado exitosamente para usuario ID {userId}");
            return Result.Success();
        }

        public async Task<Result> ValidatePinAttemptAsync(int userId)
        {
            var blocked = await IsPinBlockedAsync(userId);
            if (blocked)
                return Result.Failure("Demasiados intentos fallidos. Intente nuevamente en 15 minutos.");

            return Result.Success();
        }

        public async Task RegisterFailedPinAttemptAsync(int userId)
        {
            var cacheKey = $"{PinBlockPrefix}{userId}";
            var attempts = _cache.Get<int?>(cacheKey) ?? 0;
            attempts++;

            if (attempts >= MaxPinAttempts)
            {
                _cache.Set(cacheKey, attempts, TimeSpan.FromMinutes(PinBlockMinutes));
                LogWarning($"PIN bloqueado para usuario ID {userId} por {PinBlockMinutes} minutos tras {attempts} intentos fallidos.");
            }
            else
            {
                _cache.Set(cacheKey, attempts, TimeSpan.FromMinutes(PinBlockMinutes));
                LogWarning($"Intento fallido de PIN #{attempts} para usuario ID {userId}");
            }

            await Task.CompletedTask;
        }

        public async Task<bool> IsPinBlockedAsync(int userId)
        {
            var cacheKey = $"{PinBlockPrefix}{userId}";
            var attempts = await Task.FromResult(_cache.Get<int?>(cacheKey) ?? 0);
            return attempts >= MaxPinAttempts;
        }

        public string GenerateDeviceTokenValue()
        {
            return Guid.NewGuid().ToString("N");
        }

        public async Task<Result> RegisterLoginAsync(AppUser user, HttpContext httpContext, bool isGoogleLogin = false)
        {
            try
            {
                var roleName = user.Role?.RoleName ?? "Usuario";

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new Claim(ClaimTypes.Name, user.UserName),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, roleName),
                    new Claim("ApartamentoId", user.ApartamentoId.ToString()),
                    new Claim("IsAdmin", user.IsAdmin.ToString().ToLower())
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTime.UtcNow.AddMinutes(60),
                    IssuedUtc = DateTime.UtcNow,
                    AllowRefresh = true
                };

                await httpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity),
                    authProperties);

                // Establecer datos de sesión (para compatibilidad con EnsureSessionMiddleware)
                httpContext.Session.SetString("UserName", user.UserName);
                httpContext.Session.SetString("IsAdmin", user.IsAdmin.ToString().ToLower());
                httpContext.Session.SetString("RoleName", roleName);
                httpContext.Session.SetString("ApartamentoId", user.ApartamentoId.ToString());

                // Generar cookie DeviceToken (solo para OTP/Google, no para Google si isGoogleLogin=true)
                // La cookie se genera siempre en login exitoso para permitir PIN en el futuro
                var deviceToken = GenerateDeviceTokenValue();
                httpContext.Response.Cookies.Append("Convive_DeviceToken", deviceToken, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Lax,
                    Expires = DateTime.UtcNow.AddDays(30)
                });

                LogInfo($"Login exitoso: User={user.UserName}, Role={roleName}, GoogleLogin={isGoogleLogin}");
                return Result.Success();
            }
            catch (Exception ex)
            {
                LogError($"Error al registrar login para usuario ID {user.UserId}", ex);
                return Result.Failure("Error al iniciar sesión. Intente nuevamente.");
            }
        }

        private static string ComputeSha256Hash(string rawData)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(rawData));
            var builder = new StringBuilder();
            foreach (var b in bytes)
                builder.Append(b.ToString("x2"));
            return builder.ToString();
        }
    }
}
