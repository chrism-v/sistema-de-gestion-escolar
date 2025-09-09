using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaGestionEscolar.Models.Entities
{
    public class Asistencia
    {
        public int Id { get; set; }

        public int EventoId { get; set; }

        public int PadreId { get; set; }

        public int AlumnoId { get; set; }

        [Required]
        public string Estado { get; set; } // "Presente", "Ausente", "Justificado"

        public string Observaciones { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public int? RegistradoPor { get; set; }

        // Navegación
        [ForeignKey("EventoId")]
        public virtual Evento Evento { get; set; }

        [ForeignKey("PadreId")]
        public virtual Padre Padre { get; set; }

        [ForeignKey("AlumnoId")]
        public virtual Alumno Alumno { get; set; }

        [ForeignKey("RegistradoPor")]
        public virtual Usuario RegistradoPorUsuario { get; set; }
    }
}
