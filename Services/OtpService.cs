using System.Security.Cryptography;
using System.Text;
using Condominio.Web.Models;
using Condominio.Web.Repositories.Interfaces;
using Condominio.Web.Services.Interfaces;
using Condominio.Web.Services.Utils;

namespace Condominio.Web.Services
{
    public class OtpService : BaseService<OtpService>, IOtpService
    {
        private readonly IOtpCodeRepository _otpCodeRepository;
        private readonly IUserRepository _userRepository;

        public OtpService(
            IOtpCodeRepository otpCodeRepository,
            IUserRepository userRepository,
            ICurrentUserService currentUserService,
            ILogger<OtpService> logger)
            : base(logger, currentUserService)
        {
            _otpCodeRepository = otpCodeRepository;
            _userRepository = userRepository;
        }

        public async Task<Result<OtpCode>> GenerateOtpAsync(int userId)
        {
            try
            {
                // Verificar que el usuario existe
                var user = await _userRepository.GetByIdAsync(userId);
                if (user == null)
                    return Result<OtpCode>.Failure("Usuario no encontrado.");

                if (!user.IsActive)
                    return Result<OtpCode>.Failure("El usuario no está activo.");

                // Invalidar OTPs activos previos (CB-AUT-03)
                await _otpCodeRepository.InvalidateActiveOtpsAsync(userId);

                // Generar código aleatorio de 6 dígitos
                var plainCode = GenerateRandom6DigitCode();
                var hash = ComputeSha256Hash(plainCode);

                var otpCode = new OtpCode
                {
                    UserId = userId,
                    Code = hash,
                    ExpiresAt = DateTime.UtcNow.AddMinutes(5),
                    IsUsed = false,
                    CreatedAt = DateTime.UtcNow
                };

                await _otpCodeRepository.CreateAsync(otpCode);

                // Retornar el OTP con el código en texto plano (solo visible una vez para el Admin)
                otpCode.Code = plainCode;

                LogInfo($"OTP generado para usuario ID {userId}");
                return Result<OtpCode>.Success(otpCode);
            }
            catch (Exception ex)
            {
                LogError("Error al generar OTP", ex);
                return Result<OtpCode>.Failure("Error al generar el código OTP.");
            }
        }

        public async Task<Result> ValidateOtpAsync(string code, int userId)
        {
            try
            {
                if (code.Length != 6 || !code.All(char.IsDigit))
                    return Result.Failure("El código OTP debe ser numérico de 6 dígitos.");

                var otp = await _otpCodeRepository.GetValidOtpAsync(userId);
                if (otp == null)
                    return Result.Failure("El código OTP ha expirado. Solicite uno nuevo al administrador.");

                var hash = ComputeSha256Hash(code);
                if (otp.Code != hash)
                    return Result.Failure("Código OTP inválido.");

                await _otpCodeRepository.MarkAsUsedAsync(otp.OtpId);
                LogInfo($"OTP validado exitosamente para usuario ID {userId}");
                return Result.Success();
            }
            catch (Exception ex)
            {
                LogError("Error al validar OTP", ex);
                return Result.Failure("Error al validar el código OTP.");
            }
        }

        private static string GenerateRandom6DigitCode()
        {
            var random = RandomNumberGenerator.GetInt32(100000, 999999);
            return random.ToString("D6");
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
