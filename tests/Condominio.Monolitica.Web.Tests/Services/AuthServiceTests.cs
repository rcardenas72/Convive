using Condominio.Web.Models;
using Condominio.Web.Repositories.Interfaces;
using Condominio.Web.Services;
using Condominio.Web.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace Condominio.Monolitica.Web.Tests.Services;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _userRepoMock;
    private readonly Mock<IOtpCodeRepository> _otpRepoMock;
    private readonly IMemoryCache _cache;
    private readonly Mock<IHttpContextAccessor> _httpContextAccessorMock;
    private readonly Mock<ICurrentUserService> _currentUserServiceMock;
    private readonly Mock<ILogger<AuthService>> _loggerMock;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _userRepoMock = new Mock<IUserRepository>();
        _otpRepoMock = new Mock<IOtpCodeRepository>();
        _cache = new MemoryCache(new MemoryCacheOptions());
        _httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        _currentUserServiceMock = new Mock<ICurrentUserService>();
        _loggerMock = new Mock<ILogger<AuthService>>();

        _currentUserServiceMock.Setup(x => x.GetUsername()).Returns("test-user");
        _httpContextAccessorMock.Setup(x => x.HttpContext).Returns((HttpContext?)null);

        _authService = new AuthService(
            _userRepoMock.Object,
            _otpRepoMock.Object,
            _cache,
            _httpContextAccessorMock.Object,
            _currentUserServiceMock.Object,
            _loggerMock.Object
        );
    }

    #region ValidateOtpAsync (C-03)

    [Fact]
    public async Task ValidateOtpAsync_WithValidCode_ReturnsSuccessAndUsesGetByIdWithRoleAsync()
    {
        // Arrange
        var userId = 1;
        var code = "123456";
        var expectedHash = ComputeSha256ForTest(code);

        var otpCode = new OtpCode
        {
            OtpId = 1,
            UserId = userId,
            Code = expectedHash,
            ExpiresAt = DateTime.UtcNow.AddMinutes(5),
            IsUsed = false
        };

        var user = new AppUser
        {
            UserId = userId,
            UserName = "testuser",
            Email = "test@example.com",
            RoleId = 1,
            Role = new Role { RoleId = 1, RoleName = "Vecino" }
        };

        _otpRepoMock.Setup(x => x.GetValidOtpAsync(userId))
            .ReturnsAsync(otpCode);

        _otpRepoMock.Setup(x => x.MarkAsUsedAsync(otpCode.OtpId))
            .Returns(Task.CompletedTask);

        _userRepoMock.Setup(x => x.GetByIdWithRoleAsync(userId))
            .ReturnsAsync(user);

        // Act
        var result = await _authService.ValidateOtpAsync(code, userId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.UserId.Should().Be(userId);
        result.Data.Role.Should().NotBeNull();
        result.Data.Role.RoleName.Should().Be("Vecino");

        // Verificar que se llamó a GetByIdWithRoleAsync (C-03) y no a GetByIdAsync
        _userRepoMock.Verify(x => x.GetByIdWithRoleAsync(userId), Times.Once);
        _userRepoMock.Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Never);
        _otpRepoMock.Verify(x => x.MarkAsUsedAsync(otpCode.OtpId), Times.Once);
    }

    [Fact]
    public async Task ValidateOtpAsync_WithExpiredOtp_ReturnsFailure()
    {
        // Arrange
        var userId = 1;
        _otpRepoMock.Setup(x => x.GetValidOtpAsync(userId))
            .ReturnsAsync((OtpCode?)null);

        // Act
        var result = await _authService.ValidateOtpAsync("123456", userId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Contain("expirado");
    }

    [Fact]
    public async Task ValidateOtpAsync_WithInvalidCode_ReturnsFailure()
    {
        // Arrange
        var userId = 1;
        var validCode = "123456";
        var wrongCode = "654321";
        var hash = ComputeSha256ForTest(validCode);

        var otpCode = new OtpCode
        {
            OtpId = 1,
            UserId = userId,
            Code = hash,
            ExpiresAt = DateTime.UtcNow.AddMinutes(5),
            IsUsed = false
        };

        _otpRepoMock.Setup(x => x.GetValidOtpAsync(userId))
            .ReturnsAsync(otpCode);

        // Act
        var result = await _authService.ValidateOtpAsync(wrongCode, userId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Be("Código OTP inválido.");
    }

    [Fact]
    public async Task ValidateOtpAsync_WhenUserNotFoundAfterOtp_ReturnsFailure()
    {
        // Arrange
        var userId = 1;
        var code = "123456";
        var hash = ComputeSha256ForTest(code);

        var otpCode = new OtpCode
        {
            OtpId = 1,
            UserId = userId,
            Code = hash,
            ExpiresAt = DateTime.UtcNow.AddMinutes(5),
            IsUsed = false
        };

        _otpRepoMock.Setup(x => x.GetValidOtpAsync(userId))
            .ReturnsAsync(otpCode);

        _otpRepoMock.Setup(x => x.MarkAsUsedAsync(otpCode.OtpId))
            .Returns(Task.CompletedTask);

        _userRepoMock.Setup(x => x.GetByIdWithRoleAsync(userId))
            .ReturnsAsync((AppUser?)null);

        // Act
        var result = await _authService.ValidateOtpAsync(code, userId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Be("Usuario no encontrado.");
    }

    #endregion

    #region ValidatePinAsync

    [Fact]
    public async Task ValidatePinAsync_WithValidPin_ReturnsSuccess()
    {
        // Arrange
        var userId = 1;
        var pin = "1234";
        var pinHash = BCrypt.Net.BCrypt.HashPassword(pin);

        var user = new AppUser
        {
            UserId = userId,
            UserName = "testuser",
            PinHash = pinHash,
            PinEnabled = true
        };

        _userRepoMock.Setup(x => x.GetByIdAsync(userId))
            .ReturnsAsync(user);

        // Act
        var result = await _authService.ValidatePinAsync(userId, pin);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.UserId.Should().Be(userId);
    }

    [Fact]
    public async Task ValidatePinAsync_WithWrongPin_ReturnsFailure()
    {
        // Arrange
        var userId = 1;
        var correctPin = "1234";
        var wrongPin = "5678";
        var pinHash = BCrypt.Net.BCrypt.HashPassword(correctPin);

        var user = new AppUser
        {
            UserId = userId,
            PinHash = pinHash,
            PinEnabled = true
        };

        _userRepoMock.Setup(x => x.GetByIdAsync(userId))
            .ReturnsAsync(user);

        // Act
        var result = await _authService.ValidatePinAsync(userId, wrongPin);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Be("PIN incorrecto.");
    }

    [Fact]
    public async Task ValidatePinAsync_WithNoPinConfigured_ReturnsFailure()
    {
        // Arrange
        var userId = 1;
        var user = new AppUser
        {
            UserId = userId,
            PinHash = null,
            PinEnabled = false
        };

        _userRepoMock.Setup(x => x.GetByIdAsync(userId))
            .ReturnsAsync(user);

        // Act
        var result = await _authService.ValidatePinAsync(userId, "1234");

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Contain("No ha configurado un PIN");
    }

    [Fact]
    public async Task ValidatePinAsync_WithNonNumericPin_ReturnsFailure()
    {
        // Arrange
        var userId = 1;

        // Act
        var result = await _authService.ValidatePinAsync(userId, "abcd");

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Be("El PIN debe ser numérico de 4 dígitos.");
    }

    [Fact]
    public async Task ValidatePinAsync_WithWrongLengthPin_ReturnsFailure()
    {
        // Arrange
        var userId = 1;

        // Act
        var result = await _authService.ValidatePinAsync(userId, "12");

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Be("El PIN debe ser numérico de 4 dígitos.");
    }

    [Fact]
    public async Task ValidatePinAsync_WhenUserNotFound_ReturnsFailure()
    {
        // Arrange
        var userId = 1;
        _userRepoMock.Setup(x => x.GetByIdAsync(userId))
            .ReturnsAsync((AppUser?)null);

        // Act
        var result = await _authService.ValidatePinAsync(userId, "1234");

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Be("Usuario no encontrado.");
    }

    #endregion

    #region SetPinAsync

    [Fact]
    public async Task SetPinAsync_WithNewUser_SetsPinSuccessfully()
    {
        // Arrange
        var userId = 1;
        var newPin = "4321";

        var user = new AppUser
        {
            UserId = userId,
            PinHash = null,
            PinEnabled = false,
            MustChangePin = true
        };

        _userRepoMock.Setup(x => x.GetByIdAsync(userId))
            .ReturnsAsync(user);

        _userRepoMock.Setup(x => x.UpdateAsync(It.IsAny<AppUser>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _authService.SetPinAsync(userId, newPin);

        // Assert
        result.IsSuccess.Should().BeTrue();
        user.PinEnabled.Should().BeTrue();
        user.MustChangePin.Should().BeFalse();
        user.PinHash.Should().NotBeNull();
        BCrypt.Net.BCrypt.Verify(newPin, user.PinHash).Should().BeTrue();
        _userRepoMock.Verify(x => x.UpdateAsync(user), Times.Once);
    }

    [Fact]
    public async Task SetPinAsync_WithExistingPin_RequiresCurrentPin()
    {
        // Arrange
        var userId = 1;
        var currentPin = "1234";
        var newPin = "4321";
        var pinHash = BCrypt.Net.BCrypt.HashPassword(currentPin);

        var user = new AppUser
        {
            UserId = userId,
            PinHash = pinHash,
            PinEnabled = true
        };

        _userRepoMock.Setup(x => x.GetByIdAsync(userId))
            .ReturnsAsync(user);

        // Act
        var result = await _authService.SetPinAsync(userId, newPin);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Be("Debe ingresar su PIN actual para cambiarlo.");
    }

    [Fact]
    public async Task SetPinAsync_WithExistingPinAndWrongCurrentPin_ReturnsFailure()
    {
        // Arrange
        var userId = 1;
        var currentPin = "1234";
        var wrongCurrentPin = "5678";
        var newPin = "4321";
        var pinHash = BCrypt.Net.BCrypt.HashPassword(currentPin);

        var user = new AppUser
        {
            UserId = userId,
            PinHash = pinHash,
            PinEnabled = true
        };

        _userRepoMock.Setup(x => x.GetByIdAsync(userId))
            .ReturnsAsync(user);

        // Act
        var result = await _authService.SetPinAsync(userId, newPin, wrongCurrentPin);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Be("El PIN actual no es correcto.");
    }

    [Fact]
    public async Task SetPinAsync_WithExistingPinAndCorrectCurrentPin_ChangesPin()
    {
        // Arrange
        var userId = 1;
        var currentPin = "1234";
        var newPin = "4321";
        var pinHash = BCrypt.Net.BCrypt.HashPassword(currentPin);

        var user = new AppUser
        {
            UserId = userId,
            PinHash = pinHash,
            PinEnabled = true
        };

        _userRepoMock.Setup(x => x.GetByIdAsync(userId))
            .ReturnsAsync(user);

        _userRepoMock.Setup(x => x.UpdateAsync(It.IsAny<AppUser>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _authService.SetPinAsync(userId, newPin, currentPin);

        // Assert
        result.IsSuccess.Should().BeTrue();
        BCrypt.Net.BCrypt.Verify(newPin, user.PinHash).Should().BeTrue();
        _userRepoMock.Verify(x => x.UpdateAsync(user), Times.Once);
    }

    [Fact]
    public async Task SetPinAsync_WithInvalidPinFormat_ReturnsFailure()
    {
        // Arrange
        var userId = 1;

        // Act
        var result = await _authService.SetPinAsync(userId, "12");

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Be("El PIN debe ser numérico de 4 dígitos.");
    }

    [Fact]
    public async Task SetPinAsync_WhenUserNotFound_ReturnsFailure()
    {
        // Arrange
        var userId = 1;
        _userRepoMock.Setup(x => x.GetByIdAsync(userId))
            .ReturnsAsync((AppUser?)null);

        // Act
        var result = await _authService.SetPinAsync(userId, "1234");

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Be("Usuario no encontrado.");
    }

    #endregion

    #region ValidatePinAttemptAsync / IsPinBlockedAsync (CB-AUT-08)

    [Fact]
    public async Task ValidatePinAttemptAsync_WhenNotBlocked_ReturnsSuccess()
    {
        // Arrange - no entries in cache

        // Act
        var result = await _authService.ValidatePinAttemptAsync(1);

        // Assert
        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task ValidatePinAttemptAsync_WhenBlocked_ReturnsFailure()
    {
        // Arrange - register 3 failed attempts to trigger block
        var userId = 1;
        for (int i = 0; i < 3; i++)
        {
            await _authService.RegisterFailedPinAttemptAsync(userId);
        }

        // Act
        var result = await _authService.ValidatePinAttemptAsync(userId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Demasiados intentos fallidos");
    }

    [Fact]
    public async Task IsPinBlockedAsync_AfterThreeAttempts_ReturnsTrue()
    {
        // Arrange
        var userId = 1;
        for (int i = 0; i < 3; i++)
        {
            await _authService.RegisterFailedPinAttemptAsync(userId);
        }

        // Act
        var blocked = await _authService.IsPinBlockedAsync(userId);

        // Assert
        blocked.Should().BeTrue();
    }

    [Fact]
    public async Task IsPinBlockedAsync_AfterTwoAttempts_ReturnsFalse()
    {
        // Arrange
        var userId = 1;
        await _authService.RegisterFailedPinAttemptAsync(userId);
        await _authService.RegisterFailedPinAttemptAsync(userId);

        // Act
        var blocked = await _authService.IsPinBlockedAsync(userId);

        // Assert
        blocked.Should().BeFalse();
    }

    [Fact]
    public async Task IsPinBlockedAsync_WithNoAttempts_ReturnsFalse()
    {
        // Act
        var blocked = await _authService.IsPinBlockedAsync(999);

        // Assert
        blocked.Should().BeFalse();
    }

    [Fact]
    public async Task PinBlocking_ResetsAfterCacheExpiry()
    {
        // Arrange
        var userId = 1;

        // Register 3 attempts
        for (int i = 0; i < 3; i++)
        {
            await _authService.RegisterFailedPinAttemptAsync(userId);
        }

        // Verify blocked
        (await _authService.IsPinBlockedAsync(userId)).Should().BeTrue();

        // Remove cache entry (simulating expiry)
        _cache.Remove($"pin_block_{userId}");

        // Act
        var blocked = await _authService.IsPinBlockedAsync(userId);

        // Assert
        blocked.Should().BeFalse();
    }

    #endregion

    #region ValidateGoogleLoginAsync

    [Fact]
    public async Task ValidateGoogleLoginAsync_WithExistingGoogleId_ReturnsSuccess()
    {
        // Arrange
        var googleId = "google123";
        var email = "user@gmail.com";
        var user = new AppUser
        {
            UserId = 1,
            UserName = "testuser",
            Email = email,
            GoogleId = googleId,
            IsActive = true
        };

        _userRepoMock.Setup(x => x.GetByGoogleIdAsync(googleId))
            .ReturnsAsync(user);

        // Act
        var result = await _authService.ValidateGoogleLoginAsync(googleId, email);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.UserId.Should().Be(1);
        // Should NOT call GetByEmailAsync because GoogleId matched first
        _userRepoMock.Verify(x => x.GetByEmailAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task ValidateGoogleLoginAsync_WithNewGoogleIdButExistingEmail_LinksAccount()
    {
        // Arrange
        var googleId = "google_new";
        var email = "user@gmail.com";
        var user = new AppUser
        {
            UserId = 1,
            UserName = "testuser",
            Email = email,
            GoogleId = null,
            IsActive = true
        };

        _userRepoMock.Setup(x => x.GetByGoogleIdAsync(googleId))
            .ReturnsAsync((AppUser?)null);

        _userRepoMock.Setup(x => x.GetByEmailAsync(email))
            .ReturnsAsync(user);

        _userRepoMock.Setup(x => x.UpdateAsync(It.IsAny<AppUser>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _authService.ValidateGoogleLoginAsync(googleId, email);

        // Assert
        result.IsSuccess.Should().BeTrue();
        user.GoogleId.Should().Be(googleId); // Se vinculó el GoogleId
        _userRepoMock.Verify(x => x.UpdateAsync(user), Times.Once);
    }

    [Fact]
    public async Task ValidateGoogleLoginAsync_WithUnregisteredEmail_ReturnsFailure()
    {
        // Arrange
        var googleId = "google_new";
        var email = "unknown@gmail.com";

        _userRepoMock.Setup(x => x.GetByGoogleIdAsync(googleId))
            .ReturnsAsync((AppUser?)null);

        _userRepoMock.Setup(x => x.GetByEmailAsync(email))
            .ReturnsAsync((AppUser?)null);

        // Act
        var result = await _authService.ValidateGoogleLoginAsync(googleId, email);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Be("No tiene acceso al sistema. Contacte al administrador.");
    }

    [Fact]
    public async Task ValidateGoogleLoginAsync_WithInactiveUser_ReturnsFailure()
    {
        // Arrange
        var googleId = "google_new";
        var email = "user@gmail.com";
        var user = new AppUser
        {
            UserId = 1,
            Email = email,
            GoogleId = null,
            IsActive = false
        };

        _userRepoMock.Setup(x => x.GetByGoogleIdAsync(googleId))
            .ReturnsAsync((AppUser?)null);

        _userRepoMock.Setup(x => x.GetByEmailAsync(email))
            .ReturnsAsync(user);

        // Act
        var result = await _authService.ValidateGoogleLoginAsync(googleId, email);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Contain("inactiva");
    }

    #endregion

    #region GenerateDeviceTokenValue

    [Fact]
    public void GenerateDeviceTokenValue_ReturnsNonEmptyString()
    {
        // Act
        var token = _authService.GenerateDeviceTokenValue();

        // Assert
        token.Should().NotBeNullOrEmpty();
        token.Length.Should().Be(32); // GUID sin guiones = 32 chars
    }

    [Fact]
    public void GenerateDeviceTokenValue_ReturnsUniqueTokens()
    {
        // Act
        var token1 = _authService.GenerateDeviceTokenValue();
        var token2 = _authService.GenerateDeviceTokenValue();

        // Assert
        token1.Should().NotBe(token2);
    }

    #endregion

    #region Helpers

    /// <summary>
    /// Reproduce el mismo algoritmo SHA256 que usa AuthService para generar el hash esperado.
    /// </summary>
    private static string ComputeSha256ForTest(string rawData)
    {
        var bytes = System.Security.Cryptography.SHA256.HashData(
            System.Text.Encoding.UTF8.GetBytes(rawData));
        var builder = new System.Text.StringBuilder();
        foreach (var b in bytes)
            builder.Append(b.ToString("x2"));
        return builder.ToString();
    }

    #endregion
}
