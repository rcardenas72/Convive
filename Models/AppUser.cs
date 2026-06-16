using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Condominio.Web.Models.Shared;

namespace Condominio.Web.Models
{
    public class AppUser : AuditableEntity
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Nombre de Usuario")]
        public string UserName { get; set; } = string.Empty;

        [StringLength(60)]
        [Display(Name = "Nombres")]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(60)]
        [Display(Name = "Apellidos")]
        public string LastName { get; set; } = string.Empty;

        [StringLength(50)]
        [EmailAddress]
        public string Email { get; set; }= string.Empty;

        [Required]
        public int RoleId { get; set; }

        // Propiedad de navegación a Rol
        public Role Role { get; set; } = null!;

        [NotMapped]
        [Display(Name = "Rol")]
        public string RoleName => Role?.RoleName ?? string.Empty;

        [Display(Name = "¿Es Administrador?")]
        public bool IsAdmin { get; set; }

        [DisplayName("Activo")]
        public bool IsActive { get; set; } = true;

        [StringLength(11)]
        [Display(Name = "Teléfono")]
        public string Telefono { get; set; } = string.Empty;

        [Display(Name = "Apartamento")]
        public int ApartamentoId { get; set; }

        // Navegación
        public Apartamento Apartamento { get; set; } = null!;

        [Display(Name = "Hash PIN")]
        public string? PinHash { get; set; }

        [Display(Name = "PIN Habilitado")]
        public bool PinEnabled { get; set; }

        [Display(Name = "Google ID")]
        public string? GoogleId { get; set; }

        [StringLength(20)]
        [Display(Name = "Tipo de Propietario")]
        public string PropietarioTipo { get; set; } = string.Empty; // "Propietario" o "Inquilino"

        [Display(Name = "Debe cambiar PIN")]
        public bool MustChangePin { get; set; }

        public string FullName => $"{FirstName} {LastName}";
    }
}
