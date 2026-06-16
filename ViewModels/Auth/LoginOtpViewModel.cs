using System.ComponentModel.DataAnnotations;

namespace Condominio.Web.ViewModels.Auth
{
    public class LoginOtpViewModel
    {
        [Required(ErrorMessage = "El código OTP es obligatorio.")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "El código OTP debe ser de 6 dígitos.")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "El código OTP debe ser numérico de 6 dígitos.")]
        [Display(Name = "Código OTP")]
        public string Code { get; set; } = string.Empty;

        public int UserId { get; set; }
    }
}
