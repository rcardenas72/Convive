using Condominio.Web.ViewModels.Admin;
using System.ComponentModel.DataAnnotations;

namespace Condominio.Monolitica.Web.Tests.ViewModels;

public class PreRegisterViewModelValidationTests
{
    [Fact]
    public void PreRegisterViewModel_ValidData_ShouldPassValidation()
    {
        // Arrange
        var model = new PreRegisterViewModel
        {
            FirstName = "Juan",
            LastName = "Pérez",
            Email = "juan@example.com",
            Telefono = "04121234567",
            ApartamentoId = 1,
            PropietarioTipo = "Propietario"
        };

        // Act
        var errors = ValidateModel(model);

        // Assert
        errors.Should().BeEmpty();
    }

    [Fact]
    public void PreRegisterViewModel_PhoneRequired_ShouldHaveValidationError()
    {
        // Arrange
        var model = new PreRegisterViewModel
        {
            FirstName = "Juan",
            LastName = "Pérez",
            Email = "juan@example.com",
            Telefono = "",  // Obligatorio
            ApartamentoId = 1,
            PropietarioTipo = "Propietario"
        };

        // Act
        var errors = ValidateModel(model);

        // Assert
        errors.Should().Contain(e => e.MemberNames.Contains("Telefono"));
    }

    [Fact]
    public void PreRegisterViewModel_InvalidPhoneLength_ShouldHaveValidationError()
    {
        // Arrange - 10 dígitos en lugar de 11
        var model = new PreRegisterViewModel
        {
            FirstName = "Juan",
            LastName = "Pérez",
            Email = "juan@example.com",
            Telefono = "0412123456",
            ApartamentoId = 1,
            PropietarioTipo = "Propietario"
        };

        // Act
        var errors = ValidateModel(model);

        // Assert
        errors.Should().Contain(e => e.MemberNames.Contains("Telefono")
            && (e.ErrorMessage!.Contains("11 dígitos", StringComparison.OrdinalIgnoreCase)
                || e.ErrorMessage!.Contains("dígitos", StringComparison.OrdinalIgnoreCase)));
    }

    [Fact]
    public void PreRegisterViewModel_InvalidPhoneFormat_ShouldHaveValidationError()
    {
        // Arrange - caracteres no numéricos
        var model = new PreRegisterViewModel
        {
            FirstName = "Juan",
            LastName = "Pérez",
            Email = "juan@example.com",
            Telefono = "0412-1234567",
            ApartamentoId = 1,
            PropietarioTipo = "Propietario"
        };

        // Act
        var errors = ValidateModel(model);

        // Assert
        errors.Should().Contain(e => e.MemberNames.Contains("Telefono"));
    }

    [Fact]
    public void PreRegisterViewModel_InvalidEmail_ShouldHaveValidationError()
    {
        // Arrange
        var model = new PreRegisterViewModel
        {
            FirstName = "Juan",
            LastName = "Pérez",
            Email = "no-es-un-email",
            Telefono = "04121234567",
            ApartamentoId = 1,
            PropietarioTipo = "Propietario"
        };

        // Act
        var errors = ValidateModel(model);

        // Assert
        errors.Should().Contain(e => e.MemberNames.Contains("Email")
            && e.ErrorMessage!.Contains("email", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void PreRegisterViewModel_EmailRequired_ShouldHaveValidationError()
    {
        // Arrange
        var model = new PreRegisterViewModel
        {
            FirstName = "Juan",
            LastName = "Pérez",
            Email = "",
            Telefono = "04121234567",
            ApartamentoId = 1,
            PropietarioTipo = "Propietario"
        };

        // Act
        var errors = ValidateModel(model);

        // Assert
        errors.Should().Contain(e => e.MemberNames.Contains("Email"));
    }

    [Fact]
    public void PreRegisterViewModel_FirstNameIsRequired_ShouldHaveValidationError()
    {
        // Arrange
        var model = new PreRegisterViewModel
        {
            FirstName = "",
            LastName = "Pérez",
            Email = "juan@example.com",
            Telefono = "04121234567",
            ApartamentoId = 1,
            PropietarioTipo = "Propietario"
        };

        // Act
        var errors = ValidateModel(model);

        // Assert
        errors.Should().Contain(e => e.MemberNames.Contains("FirstName"));
    }

    [Fact]
    public void PreRegisterViewModel_LastNameIsRequired_ShouldHaveValidationError()
    {
        // Arrange
        var model = new PreRegisterViewModel
        {
            FirstName = "Juan",
            LastName = "",
            Email = "juan@example.com",
            Telefono = "04121234567",
            ApartamentoId = 1,
            PropietarioTipo = "Propietario"
        };

        // Act
        var errors = ValidateModel(model);

        // Assert
        errors.Should().Contain(e => e.MemberNames.Contains("LastName"));
    }

    [Fact]
    public void PreRegisterViewModel_ApartamentoDefault_DoesNotTriggerRequiredValidation()
    {
        // Arrange - ApartamentoId = 0 por defecto
        // NOTA: [Required] en tipos int no-nullables no valida el valor 0 (default).
        // La validación se realiza en el controlador (AdminAuthController.PreRegister POST).
        var model = new PreRegisterViewModel
        {
            FirstName = "Juan",
            LastName = "Pérez",
            Email = "juan@example.com",
            Telefono = "04121234567",
            ApartamentoId = 0,
            PropietarioTipo = "Propietario"
        };

        // Act
        var errors = ValidateModel(model);

        // Assert
        errors.Should().BeEmpty();
    }

    [Fact]
    public void PreRegisterViewModel_PropietarioTipoIsRequired_ShouldHaveValidationError()
    {
        // Arrange
        var model = new PreRegisterViewModel
        {
            FirstName = "Juan",
            LastName = "Pérez",
            Email = "juan@example.com",
            Telefono = "04121234567",
            ApartamentoId = 1,
            PropietarioTipo = ""
        };

        // Act
        var errors = ValidateModel(model);

        // Assert
        errors.Should().Contain(e => e.MemberNames.Contains("PropietarioTipo"));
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
