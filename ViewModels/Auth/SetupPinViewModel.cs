using System.ComponentModel.DataAnnotations;

namespace Condominio.Web.ViewModels.Auth
{
    public class SetupPinViewModel
    {
        [Required(ErrorMessage = "El nuevo PIN es obligatorio.")]
        [StringLength(4, MinimumLength = 4, ErrorMessage = "El PIN debe ser de 4 dígitos.")]
        [RegularExpression(@"^\d{4}$", ErrorMessage = "El PIN debe ser numérico de 4 dígitos.")]
        [DataType(DataType.Password)]
        [Display(Name = "Nuevo PIN")]
        public string NewPin { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe confirmar el nuevo PIN.")]
        [Compare("NewPin", ErrorMessage = "Los PIN no coinciden.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmar PIN")]
        public string ConfirmPin { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "PIN Actual")]
        public string? CurrentPin { get; set; }
    }
}
