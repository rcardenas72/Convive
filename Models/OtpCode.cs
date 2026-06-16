using System.ComponentModel.DataAnnotations;
using Condominio.Web.Models.Shared;

namespace Condominio.Web.Models
{
    public class OtpCode : AuditableEntity
    {
        [Key]
        public int OtpId { get; set; }

        public int UserId { get; set; }

        [Required]
        [StringLength(64)]
        public string Code { get; set; } = string.Empty; // SHA256 hash

        public DateTime ExpiresAt { get; set; } // UTC

        public bool IsUsed { get; set; }

        public DateTime CreatedAt { get; set; } // UTC

        // Navegación
        public AppUser User { get; set; } = null!;
    }
}
