using System.Text.RegularExpressions;
using Condominio.Web.Models;
using Condominio.Web.Repositories.Interfaces;
using Condominio.Web.Services.Interfaces;
using Condominio.Web.Services.Utils;
using Condominio.Web.ViewModels.Admin;

namespace Condominio.Web.Services
{
    public class PreRegisterService : BaseService<PreRegisterService>, IPreRegisterService
    {
        private readonly IUserRepository _userRepository;
        private readonly IApartamentoRepository _apartamentoRepository;

        public PreRegisterService(
            IUserRepository userRepository,
            IApartamentoRepository apartamentoRepository,
            ICurrentUserService currentUserService,
            ILogger<PreRegisterService> logger)
            : base(logger, currentUserService)
        {
            _userRepository = userRepository;
            _apartamentoRepository = apartamentoRepository;
        }

        public async Task<Result> PreRegisterAsync(PreRegisterViewModel model)
        {
            try
            {
                // Validar formato de email
                if (string.IsNullOrWhiteSpace(model.Email) ||
                    !Regex.IsMatch(model.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    return Result.Failure("El formato del email no es válido.");

                // Validar que el email no esté duplicado
                if (await _userRepository.EmailExistsAsync(model.Email.Trim()))
                    return Result.Failure("Ya existe un vecino registrado con ese email.");

                // Validar teléfono (11 dígitos)
                if (string.IsNullOrWhiteSpace(model.Telefono) ||
                    model.Telefono.Length != 11 ||
                    !model.Telefono.All(char.IsDigit))
                    return Result.Failure("El número de teléfono debe tener 11 dígitos (ej: 04121234567).");

                // Validar teléfono no duplicado
                if (await _userRepository.PhoneExistsAsync(model.Telefono))
                    return Result.Failure("Ya existe un vecino registrado con ese número de teléfono.");

                // Validar que el apartamento exista y esté activo
                if (model.ApartamentoId <= 0)
                    return Result.Failure("Debe seleccionar un apartamento.");

                var apartamento = await _apartamentoRepository.GetByIdAsync(model.ApartamentoId);
                if (apartamento == null || !apartamento.IsActive)
                    return Result.Failure("El apartamento seleccionado no existe o no está activo.");

                // Validar tipo de propietario
                if (model.PropietarioTipo != "Propietario" && model.PropietarioTipo != "Inquilino")
                    return Result.Failure("El tipo de propietario debe ser 'Propietario' o 'Inquilino'.");

                // Generar UserName automáticamente (parte del email antes de @)
                var userName = model.Email.Split('@')[0].ToLower().Trim();

                // Verificar que el username no exista ya
                if (await _userRepository.ExistsByNameAsync(userName))
                {
                    var baseName = userName;
                    var suffix = 1;
                    while (await _userRepository.ExistsByNameAsync(userName))
                    {
                        userName = $"{baseName}{suffix}";
                        suffix++;
                    }
                }

                var user = new AppUser
                {
                    UserName = userName,
                    FirstName = model.FirstName.Trim(),
                    LastName = model.LastName.Trim(),
                    Email = model.Email.Trim().ToLower(),
                    Telefono = model.Telefono,
                    ApartamentoId = model.ApartamentoId,
                    PropietarioTipo = model.PropietarioTipo,
                    RoleId = 2, // Rol "Vecino"
                    IsActive = true,
                    IsAdmin = false,
                    MustChangePin = false,
                    PinEnabled = false
                };

                await _userRepository.CreateAsync(user);
                LogInfo($"Vecino pre-registrado: {user.UserName}, Email: {user.Email}, Apt: {apartamento.Codigo}");
                return Result.Success();
            }
            catch (Exception ex)
            {
                LogError("Error al pre-registrar vecino", ex);
                return Result.Failure("Error inesperado al registrar el vecino.");
            }
        }

        public async Task<Result<List<AppUser>>> GetPreregisteredUsersAsync()
        {
            try
            {
                var users = await _userRepository.GetActiveAsync();
                return Result<List<AppUser>>.Success(users);
            }
            catch (Exception ex)
            {
                LogError("Error al obtener vecinos pre-registrados", ex);
                return Result<List<AppUser>>.Failure("Error al obtener la lista de vecinos.");
            }
        }

        public async Task<Result<List<Apartamento>>> GetActiveApartamentosAsync()
        {
            try
            {
                var apartamentos = await _apartamentoRepository.GetActiveAsync();
                return Result<List<Apartamento>>.Success(apartamentos);
            }
            catch (Exception ex)
            {
                LogError("Error al obtener apartamentos activos", ex);
                return Result<List<Apartamento>>.Failure("Error al obtener la lista de apartamentos.");
            }
        }
    }
}
