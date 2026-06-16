using Condominio.Web.ViewModels.Auth;
using System.ComponentModel.DataAnnotations;

namespace Condominio.Monolitica.Web.Tests.ViewModels;

public class LoginViewModelValidationTests
{
    [Fact]
    public void LoginViewModel_UserNameIsRequired_ShouldHaveValidationError()
    {
        // Arrange
        var model = new LoginViewModel
        {
            UserName = null, // A-04: [Required] en UserName
        };

        // Act
        var errors = ValidateModel(model);

        // Assert
        errors.Should().Contain(e => e.MemberNames.Contains("UserName")
            && e.ErrorMessage!.Contains("nombre de usuario", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void LoginViewModel_WithUserName_ShouldPassValidation()
    {
        // Arrange
        var model = new LoginViewModel
        {
            UserName = "admin",
            HasPin = false,
            HasDeviceToken = false,
            IsSuperAdmin = false
        };

        // Act
        var errors = ValidateModel(model);

        // Assert
        errors.Should().BeEmpty();
    }

    [Fact]
    public void LoginViewModel_EmptyUserName_ShouldHaveValidationError()
    {
        // Arrange
        var model = new LoginViewModel
        {
            UserName = string.Empty,
        };

        // Act
        var errors = ValidateModel(model);

        // Assert
        errors.Should().Contain(e => e.MemberNames.Contains("UserName"));
    }

    [Fact]
    public void LoginViewModel_DefaultProperties_AreSetCorrectly()
    {
        // Arrange
        var model = new LoginViewModel
        {
            UserName = "test",
            ErrorMessage = "Error test",
            InfoMessage = "Info test",
            HasPin = true,
            HasDeviceToken = true,
            IsSuperAdmin = true
        };

        // Assert
        model.UserName.Should().Be("test");
        model.ErrorMessage.Should().Be("Error test");
        model.InfoMessage.Should().Be("Info test");
        model.HasPin.Should().BeTrue();
        model.HasDeviceToken.Should().BeTrue();
        model.IsSuperAdmin.Should().BeTrue();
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
