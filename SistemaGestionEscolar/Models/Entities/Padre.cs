using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaGestionEscolar.Models.Entities
{
    public class Padre
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombres { get; set; }

        [Required]
        [StringLength(100)]
        public string Apellidos { get; set; }

        [Required]
        [StringLength(10)]
        public string Dui { get; set; }

        [StringLength(15)]
        public string Telefono { get; set; }

        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; }

        public string Direccion { get; set; }

        public bool Activo { get; set; } = true;

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public DateTime FechaActualizacion { get; set; } = DateTime.Now;

        [NotMapped]
        public string NombreCompleto => $"{Nombres} {Apellidos}";

        // Navegación
        public virtual ICollection<PadreAlumno> PadreAlumnos { get; set; }
        public virtual ICollection<Asistencia> Asistencias { get; set; }
    }
}
