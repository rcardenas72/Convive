using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Condominio.Web.ViewModels.Admin
{
    public class GenerateOtpViewModel
    {
        [Required(ErrorMessage = "Debe seleccionar un vecino.")]
        [Display(Name = "Vecino")]
        public int UserId { get; set; }

        [Display(Name = "Código Generado")]
        public string? GeneratedCode { get; set; }

        [Display(Name = "Advertencia")]
        public string? WarningMessage { get; set; }

        // Para el formulario (DropDownList)
        public List<SelectListItem>? Users { get; set; }
    }
}
