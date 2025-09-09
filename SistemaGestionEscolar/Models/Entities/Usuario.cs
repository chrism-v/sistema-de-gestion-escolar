using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaGestionEscolar.Models.Entities
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string NombreUsuario { get; set; }

        [Required]
        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(255)]
        public string PasswordHash { get; set; }

        [Required]
        public string Rol { get; set; } // "Administrador" o "Usuario"

        public bool Activo { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public DateTime FechaActualizacion { get; set; } = DateTime.Now;

        // Navegación
        public virtual ICollection<BitacoraSesion> BitacoraSesiones { get; set; }
        public virtual ICollection<BitacoraConsulta> BitacoraConsultas { get; set; }
        public virtual ICollection<Asistencia> AsistenciasRegistradas { get; set; }
    }
}
