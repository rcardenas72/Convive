using Condominio.Web.ViewModels.Admin;
using System.ComponentModel.DataAnnotations;

namespace Condominio.Monolitica.Web.Tests.ViewModels;

public class GenerateOtpViewModelValidationTests
{
    [Fact]
    public void GenerateOtpViewModel_UserIdDefault_DoesNotTriggerRequiredValidation()
    {
        // Arrange - UserId = 0 por defecto
        // NOTA: [Required] en tipos int no-nullables no valida el valor 0 (default).
        // La validación se realiza en el controlador (AdminAuthController.GenerateOtp POST).
        var model = new GenerateOtpViewModel();

        // Act
        var errors = ValidateModel(model);

        // Assert
        // [Required] no funciona con tipos value-type no-nullables,
        // por lo que no se esperan errores de validación de DataAnnotations.
        // La validación de UserId > 0 se hace en el controller.
        errors.Should().BeEmpty();
    }

    [Fact]
    public void GenerateOtpViewModel_WithValidUserId_ShouldPassValidation()
    {
        // Arrange
        var model = new GenerateOtpViewModel
        {
            UserId = 5
        };

        // Act
        var errors = ValidateModel(model);

        // Assert
        errors.Should().BeEmpty();
    }

    [Fact]
    public void GenerateOtpViewModel_GeneratedCode_IsSetAndRead()
    {
        // Arrange
        var model = new GenerateOtpViewModel
        {
            UserId = 1,
            GeneratedCode = "123456",
            WarningMessage = "Este código se muestra una sola vez."
        };

        // Assert
        model.GeneratedCode.Should().Be("123456");
        model.WarningMessage.Should().Contain("una sola vez");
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
