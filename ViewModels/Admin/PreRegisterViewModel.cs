using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Condominio.Web.ViewModels.Admin
{
    public class PreRegisterViewModel
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(60, ErrorMessage = "El nombre no debe superar los 60 caracteres.")]
        [Display(Name = "Nombres")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio.")]
        [StringLength(60, ErrorMessage = "El apellido no debe superar los 60 caracteres.")]
        [Display(Name = "Apellidos")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "El email es obligatorio.")]
        [StringLength(50, ErrorMessage = "El email no debe superar los 50 caracteres.")]
        [EmailAddress(ErrorMessage = "El formato del email no es válido.")]
        [Display(Name = "Correo Electrónico")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "El teléfono debe tener 11 dígitos.")]
        [RegularExpression(@"^\d{11}$", ErrorMessage = "El teléfono debe tener 11 dígitos (ej: 04121234567).")]
        [Display(Name = "Teléfono")]
        public string Telefono { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe seleccionar un apartamento.")]
        [Display(Name = "Apartamento")]
        public int ApartamentoId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar el tipo de propietario.")]
        [Display(Name = "Tipo")]
        public string PropietarioTipo { get; set; } = "Propietario";

        // Para el formulario (DropDownList)
        public List<SelectListItem>? Apartamentos { get; set; }

        public static readonly List<SelectListItem> PropietarioTipos = new()
        {
            new SelectListItem { Value = "Propietario", Text = "Propietario" },
            new SelectListItem { Value = "Inquilino", Text = "Inquilino" }
        };
    }
}
