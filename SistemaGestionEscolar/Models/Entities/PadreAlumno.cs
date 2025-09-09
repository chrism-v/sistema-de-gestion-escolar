using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaGestionEscolar.Models.Entities
{
    public class PadreAlumno
    {
        public int Id { get; set; }

        public int PadreId { get; set; }

        public int AlumnoId { get; set; }

        [Required]
        public string Parentesco { get; set; } // "Padre", "Madre", "Tutor", "Encargado"

        public bool Principal { get; set; } = false;

        public DateTime FechaAsignacion { get; set; } = DateTime.Now;

        // Navegación
        [ForeignKey("PadreId")]
        public virtual Padre Padre { get; set; }

        [ForeignKey("AlumnoId")]
        public virtual Alumno Alumno { get; set; }
    }
}
