using Condominio.Web.ViewModels.Auth;
using System.ComponentModel.DataAnnotations;

namespace Condominio.Monolitica.Web.Tests.ViewModels;

public class SetupPinViewModelValidationTests
{
    [Fact]
    public void SetupPinViewModel_NewPinIsRequired_ShouldHaveValidationError()
    {
        // Arrange
        var model = new SetupPinViewModel
        {
            NewPin = null!,
            ConfirmPin = "1234"
        };

        // Act
        var errors = ValidateModel(model);

        // Assert
        errors.Should().Contain(e => e.MemberNames.Contains("NewPin")
            && e.ErrorMessage!.Contains("obligatorio", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void SetupPinViewModel_ConfirmPinIsRequired_ShouldHaveValidationError()
    {
        // Arrange
        var model = new SetupPinViewModel
        {
            NewPin = "1234",
            ConfirmPin = null!
        };

        // Act
        var errors = ValidateModel(model);

        // Assert
        errors.Should().Contain(e => e.MemberNames.Contains("ConfirmPin")
            && e.ErrorMessage!.Contains("confirmar", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void SetupPinViewModel_PinsDoNotMatch_ShouldHaveValidationError()
    {
        // Arrange
        var model = new SetupPinViewModel
        {
            NewPin = "1234",
            ConfirmPin = "5678" // No coinciden
        };

        // Act
        var errors = ValidateModel(model);

        // Assert
        errors.Should().Contain(e => e.MemberNames.Contains("ConfirmPin")
            && e.ErrorMessage!.Contains("no coinciden", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void SetupPinViewModel_InvalidNewPinLength_ShouldHaveValidationError()
    {
        // Arrange
        var model = new SetupPinViewModel
        {
            NewPin = "12",      // Muy corto
            ConfirmPin = "12"
        };

        // Act
        var errors = ValidateModel(model);

        // Assert
        errors.Should().Contain(e => e.MemberNames.Contains("NewPin")
            && e.ErrorMessage!.Contains("4 dígitos", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void SetupPinViewModel_NonNumericNewPin_ShouldHaveValidationError()
    {
        // Arrange
        var model = new SetupPinViewModel
        {
            NewPin = "abcd",
            ConfirmPin = "abcd"
        };

        // Act
        var errors = ValidateModel(model);

        // Assert
        errors.Should().Contain(e => e.MemberNames.Contains("NewPin")
            && e.ErrorMessage!.Contains("numérico", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void SetupPinViewModel_ValidData_ShouldPassValidation()
    {
        // Arrange
        var model = new SetupPinViewModel
        {
            NewPin = "1234",
            ConfirmPin = "1234",
            CurrentPin = "0000" // Opcional
        };

        // Act
        var errors = ValidateModel(model);

        // Assert
        errors.Should().BeEmpty();
    }

    [Fact]
    public void SetupPinViewModel_ValidDataWithoutCurrentPin_ShouldPassValidation()
    {
        // Arrange - CurrentPin es opcional (para primer setup)
        var model = new SetupPinViewModel
        {
            NewPin = "1234",
            ConfirmPin = "1234",
            CurrentPin = null
        };

        // Act
        var errors = ValidateModel(model);

        // Assert
        errors.Should().BeEmpty();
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
