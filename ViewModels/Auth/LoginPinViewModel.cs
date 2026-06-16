using System.ComponentModel.DataAnnotations;

namespace Condominio.Web.ViewModels.Auth
{
    public class LoginPinViewModel
    {
        [Required(ErrorMessage = "El PIN es obligatorio.")]
        [StringLength(4, MinimumLength = 4, ErrorMessage = "El PIN debe ser de 4 dígitos.")]
        [RegularExpression(@"^\d{4}$", ErrorMessage = "El PIN debe ser numérico de 4 dígitos.")]
        [DataType(DataType.Password)]
        [Display(Name = "PIN")]
        public string Pin { get; set; } = string.Empty;

        public int UserId { get; set; }
    }
}
