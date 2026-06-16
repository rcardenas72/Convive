using Condominio.Web.ViewModels.Auth;
using System.ComponentModel.DataAnnotations;

namespace Condominio.Monolitica.Web.Tests.ViewModels;

public class LoginPinViewModelValidationTests
{
    [Fact]
    public void LoginPinViewModel_PinIsRequired_ShouldHaveValidationError()
    {
        // Arrange
        var model = new LoginPinViewModel
        {
            Pin = null!, // Pin obligatorio
            UserId = 1    // C-01: UserId como campo oculto
        };

        // Act
        var errors = ValidateModel(model);

        // Assert
        errors.Should().Contain(e => e.MemberNames.Contains("Pin")
            && e.ErrorMessage!.Contains("obligatorio", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void LoginPinViewModel_InvalidPinLength_ShouldHaveValidationError()
    {
        // Arrange
        var model = new LoginPinViewModel
        {
            Pin = "123",    // Solo 3 dígitos, debe ser 4
            UserId = 1
        };

        // Act
        var errors = ValidateModel(model);

        // Assert
        errors.Should().Contain(e => e.MemberNames.Contains("Pin")
            && e.ErrorMessage!.Contains("4 dígitos", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void LoginPinViewModel_NonNumericPin_ShouldHaveValidationError()
    {
        // Arrange
        var model = new LoginPinViewModel
        {
            Pin = "abcd",   // No numérico
            UserId = 1
        };

        // Act
        var errors = ValidateModel(model);

        // Assert
        errors.Should().Contain(e => e.MemberNames.Contains("Pin")
            && e.ErrorMessage!.Contains("numérico", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void LoginPinViewModel_ValidPin_ShouldPassValidation()
    {
        // Arrange
        var model = new LoginPinViewModel
        {
            Pin = "1234",   // 4 dígitos numéricos
            UserId = 1
        };

        // Act
        var errors = ValidateModel(model);

        // Assert
        errors.Should().BeEmpty();
    }

    [Fact]
    public void LoginPinViewModel_UserIdIsExposed_ShouldBeAccessible()
    {
        // Arrange (C-01: UserId como campo oculto en el formulario, disponible como propiedad)
        var model = new LoginPinViewModel
        {
            Pin = "1234",
            UserId = 42
        };

        // Assert
        model.UserId.Should().Be(42);
    }

    [Fact]
    public void LoginPinViewModel_DefaultUserId_ShouldBeZero()
    {
        // Arrange
        var model = new LoginPinViewModel();

        // Assert
        model.UserId.Should().Be(0); // Por defecto es 0, se asigna en el controller
    }

    #region Helper

    private static List<ValidationResult> ValidateModel(object model)
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(model, null, null);
        Validator.TryValidateObject(model, context, results, validateAllProperties: true);
        return results;
    }

    #endregion
}
