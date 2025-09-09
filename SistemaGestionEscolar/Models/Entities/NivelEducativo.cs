using System.ComponentModel.DataAnnotations;
using static System.Collections.Specialized.BitVector32;

namespace SistemaGestionEscolar.Models.Entities
{
    public class NivelEducativo
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Nombre { get; set; }

        public string Descripcion { get; set; }

        public bool Activo { get; set; } = true;

        // Navegación
        public virtual ICollection<Seccion> Secciones { get; set; }
        public virtual ICollection<Alumno> Alumnos { get; set; }
        public virtual ICollection<Evento> Eventos { get; set; }
        public virtual ICollection<HistorialAcademico> HistorialesAcademicos { get; set; }
    }
}
