using System.ComponentModel.DataAnnotations;

namespace SistemaGestionEscolar.Models.Entities
{
    public class TipoEvento
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        public string Descripcion { get; set; }

        public bool Activo { get; set; } = true;

        // Navegación
        public virtual ICollection<Evento> Eventos { get; set; }
    }
}
