using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace SistemaGestionEscolar.Models.ViewModels
{
    public class EventoViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del evento es requerido")]
        [Display(Name = "Nombre del Evento")]
        [StringLength(200)]
        public string Nombre { get; set; }

        [Display(Name = "Descripción")]
        [StringLength(1000)]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "La fecha es requerida")]
        [Display(Name = "Fecha")]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; }

        [Required(ErrorMessage = "La hora de inicio es requerida")]
        [Display(Name = "Hora de Inicio")]
        [DataType(DataType.Time)]
        public TimeSpan HoraInicio { get; set; }

        [Display(Name = "Hora de Fin")]
        [DataType(DataType.Time)]
        public TimeSpan? HoraFin { get; set; }

        [Display(Name = "Lugar")]
        [StringLength(200)]
        public string Lugar { get; set; }

        [Display(Name = "Tipo de Evento")]
        public int? TipoEventoId { get; set; }

        [Display(Name = "Nivel Educativo")]
        public int? NivelId { get; set; }

        [Display(Name = "Sección")]
        public int? SeccionId { get; set; }

        [Display(Name = "Obligatorio")]
        public bool Obligatorio { get; set; }

        [Display(Name = "Activo")]
        public bool Activo { get; set; } = true;

        // Para mostrar información
        public string TipoEventoNombre { get; set; }
        public string NivelNombre { get; set; }
        public string SeccionNombre { get; set; }
        public string FechaHoraFormateada { get; set; }

        // Para dropdowns
        public List<SelectListItem> TiposEventos { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Niveles { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Secciones { get; set; } = new List<SelectListItem>();

        // Estadísticas del evento
        public int TotalAsistencias { get; set; }
        public int TotalPresentes { get; set; }
        public int TotalAusentes { get; set; }
        public int TotalJustificados { get; set; }
    }
}
