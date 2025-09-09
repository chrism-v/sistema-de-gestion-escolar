using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaGestionEscolar.Models.Entities
{
    public class Evento
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Nombre { get; set; }

        public string Descripcion { get; set; }

        [Required]
        public DateTime Fecha { get; set; }

        [Required]
        public TimeSpan HoraInicio { get; set; }

        public TimeSpan? HoraFin { get; set; }

        [StringLength(200)]
        public string Lugar { get; set; }

        public int? TipoEventoId { get; set; }

        public int? NivelId { get; set; }

        public int? SeccionId { get; set; }

        public bool Obligatorio { get; set; } = false;

        public bool Activo { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        [NotMapped]
        public string FechaHoraFormateada => $"{Fecha:dd/MM/yyyy} {HoraInicio:hh\\:mm}";

        // Navegación
        [ForeignKey("TipoEventoId")]
        public virtual TipoEvento TipoEvento { get; set; }

        [ForeignKey("NivelId")]
        public virtual NivelEducativo Nivel { get; set; }

        [ForeignKey("SeccionId")]
        public virtual Seccion Seccion { get; set; }

        public virtual ICollection<Asistencia> Asistencias { get; set; }
    }
}
