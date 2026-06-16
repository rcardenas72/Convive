using System.ComponentModel.DataAnnotations;
using Condominio.Web.Models.Shared;

namespace Condominio.Web.Models
{
    public class Apartamento : AuditableEntity
    {
        [Key]
        public int ApartamentoId { get; set; }

        [Required]
        [StringLength(20)]
        [Display(Name = "Código")]
        public string Codigo { get; set; } = string.Empty; // ej: "A-101"

        [Display(Name = "Condominio")]
        public int CondominioId { get; set; } // para aislamiento futuro

        [Display(Name = "Activo")]
        public bool IsActive { get; set; } = true;
    }
}
