using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaGestionEscolar.Models.Entities
{
    public class Seccion
    {
        public int Id { get; set; }

        public int NivelId { get; set; }

        [Required]
        [StringLength(10)]
        public string Nombre { get; set; }

        public string Descripcion { get; set; }

        public bool Activo { get; set; } = true;

        // Navegación
        [ForeignKey("NivelId")]
        public virtual NivelEducativo Nivel { get; set; }
        public virtual ICollection<Alumno> Alumnos { get; set; }
        public virtual ICollection<Evento> Eventos { get; set; }
        public virtual ICollection<HistorialAcademico> HistorialesAcademicos { get; set; }
    }
}
