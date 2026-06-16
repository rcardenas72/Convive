using System.ComponentModel.DataAnnotations;

namespace Condominio.Web.ViewModels.Auth
{
    public class LoginViewModel
    {
        public bool HasPin { get; set; }
        public bool HasDeviceToken { get; set; }
        public string? ErrorMessage { get; set; }
        public string? InfoMessage { get; set; }
        public bool IsSuperAdmin { get; set; }

        [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
        public string? UserName { get; set; }
    }
}
