using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaGestionEscolar.Models.Entities
{
    public class Alumno
    {
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string Carnet { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombres { get; set; }

        [Required]
        [StringLength(100)]
        public string Apellidos { get; set; }

        [Required]
        public DateTime FechaNacimiento { get; set; }

        public int NivelId { get; set; }

        public int SeccionId { get; set; }

        public bool Activo { get; set; } = true;

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public DateTime FechaActualizacion { get; set; } = DateTime.Now;

        [NotMapped]
        public string NombreCompleto => $"{Nombres} {Apellidos}";

        [NotMapped]
        public int Edad => DateTime.Now.Year - FechaNacimiento.Year -
                          (DateTime.Now.DayOfYear < FechaNacimiento.DayOfYear ? 1 : 0);

        // Navegación
        [ForeignKey("NivelId")]
        public virtual NivelEducativo Nivel { get; set; }

        [ForeignKey("SeccionId")]
        public virtual Seccion Seccion { get; set; }

        public virtual ICollection<PadreAlumno> PadreAlumnos { get; set; }
        public virtual ICollection<Asistencia> Asistencias { get; set; }
        public virtual ICollection<HistorialAcademico> HistorialesAcademicos { get; set; }
    }
}
