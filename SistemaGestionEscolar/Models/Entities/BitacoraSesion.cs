using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaGestionEscolar.Models.Entities
{
    public class BitacoraSesion
    {
        public int Id { get; set; }

        public int UsuarioId { get; set; }

        [Required]
        public string Accion { get; set; } // "Login", "Logout"

        [StringLength(45)]
        public string IpAddress { get; set; }

        public string UserAgent { get; set; }

        public DateTime FechaHora { get; set; } = DateTime.Now;

        // Navegación
        [ForeignKey("UsuarioId")]
        public virtual Usuario Usuario { get; set; }
    }
}
