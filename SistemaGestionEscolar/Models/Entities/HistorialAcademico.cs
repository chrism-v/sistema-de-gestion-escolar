using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaGestionEscolar.Models.Entities
{
    public class HistorialAcademico
    {
        public int Id { get; set; }

        public int AlumnoId { get; set; }

        public int AnoAcademicoId { get; set; }

        public int NivelId { get; set; }

        public int SeccionId { get; set; }

        [Column(TypeName = "decimal(4,2)")]
        public decimal? PromedioFinal { get; set; }

        public string Observaciones { get; set; }

        public string Estado { get; set; } = "En Curso"; // "Aprobado", "Reprobado", "Retirado", "En Curso"

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        // Navegación
        [ForeignKey("AlumnoId")]
        public virtual Alumno Alumno { get; set; }

        [ForeignKey("AnoAcademicoId")]
        public virtual AnoAcademico AnoAcademico { get; set; }

        [ForeignKey("NivelId")]
        public virtual NivelEducativo Nivel { get; set; }

        [ForeignKey("SeccionId")]
        public virtual Seccion Seccion { get; set; }
    }
}
