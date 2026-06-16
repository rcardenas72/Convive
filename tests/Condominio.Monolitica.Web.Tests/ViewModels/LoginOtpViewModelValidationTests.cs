using Condominio.Web.ViewModels.Auth;
using System.ComponentModel.DataAnnotations;

namespace Condominio.Monolitica.Web.Tests.ViewModels;

public class LoginOtpViewModelValidationTests
{
    [Fact]
    public void LoginOtpViewModel_CodeIsRequired_ShouldHaveValidationError()
    {
        // Arrange
        var model = new LoginOtpViewModel
        {
            Code = null!,
            UserId = 1
        };

        // Act
        var errors = ValidateModel(model);

        // Assert
        errors.Should().Contain(e => e.MemberNames.Contains("Code")
            && e.ErrorMessage!.Contains("obligatorio", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void LoginOtpViewModel_InvalidCodeLength_ShouldHaveValidationError()
    {
        // Arrange
        var model = new LoginOtpViewModel
        {
            Code = "12345", // Solo 5 dígitos, debe ser 6
            UserId = 1
        };

        // Act
        var errors = ValidateModel(model);

        // Assert
        errors.Should().Contain(e => e.MemberNames.Contains("Code")
            && e.ErrorMessage!.Contains("6 dígitos", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void LoginOtpViewModel_NonNumericCode_ShouldHaveValidationError()
    {
        // Arrange
        var model = new LoginOtpViewModel
        {
            Code = "abcdef",
            UserId = 1
        };

        // Act
        var errors = ValidateModel(model);

        // Assert
        errors.Should().Contain(e => e.MemberNames.Contains("Code")
            && e.ErrorMessage!.Contains("numérico", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void LoginOtpViewModel_ValidCode_ShouldPassValidation()
    {
        // Arrange
        var model = new LoginOtpViewModel
        {
            Code = "123456",
            UserId = 1
        };

        // Act
        var errors = ValidateModel(model);

        // Assert
        errors.Should().BeEmpty();
    }

    [Fact]
    public void LoginOtpViewModel_UserIdProperty_IsExposed()
    {
        // Arrange
        var model = new LoginOtpViewModel
        {
            Code = "123456",
            UserId = 99
        };

        // Assert
        model.UserId.Should().Be(99);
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
