using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace SistemaGestionEscolar.Models.ViewModels
{
    public class ReporteViewModel
    {
        [Display(Name = "Fecha Inicio")]
        [DataType(DataType.Date)]
        public DateTime? FechaInicio { get; set; }

        [Display(Name = "Fecha Fin")]
        [DataType(DataType.Date)]
        public DateTime? FechaFin { get; set; }

        [Display(Name = "Evento")]
        public int? EventoId { get; set; }

        [Display(Name = "Nivel Educativo")]
        public int? NivelId { get; set; }

        [Display(Name = "Sección")]
        public int? SeccionId { get; set; }

        [Display(Name = "Estado de Asistencia")]
        public string Estado { get; set; }

        [Display(Name = "Carnet del Alumno")]
        public string CarnetAlumno { get; set; }

        [Display(Name = "DUI del Padre")]
        public string DuiPadre { get; set; }

        // Para dropdowns
        public List<SelectListItem> Eventos { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Niveles { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Secciones { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Estados { get; set; } = new List<SelectListItem>
        {
            new SelectListItem { Value = "", Text = "Todos" },
            new SelectListItem { Value = "Presente", Text = "Presente" },
            new SelectListItem { Value = "Ausente", Text = "Ausente" },
            new SelectListItem { Value = "Justificado", Text = "Justificado" }
        };

        // Resultados
        public List<ReporteAsistenciaDto> Resultados { get; set; } = new List<ReporteAsistenciaDto>();
        public ReporteEstadisticasDto Estadisticas { get; set; }
    }
}
