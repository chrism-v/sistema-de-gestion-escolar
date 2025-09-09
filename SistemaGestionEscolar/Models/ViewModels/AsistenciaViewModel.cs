using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace SistemaGestionEscolar.Models.ViewModels
{
    public class AsistenciaViewModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Evento")]
        public int EventoId { get; set; }

        [Required]
        [Display(Name = "Padre")]
        public int PadreId { get; set; }

        [Required]
        [Display(Name = "Alumno")]
        public int AlumnoId { get; set; }

        [Required]
        [Display(Name = "Estado")]
        public string Estado { get; set; }

        [Display(Name = "Observaciones")]
        [StringLength(500)]
        public string Observaciones { get; set; }

        // Para mostrar información
        public string EventoNombre { get; set; }
        public DateTime EventoFecha { get; set; }
        public string PadreNombre { get; set; }
        public string AlumnoNombre { get; set; }
        public string AlumnoCarnet { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string RegistradoPorNombre { get; set; }

        // Para dropdowns
        public List<SelectListItem> Eventos { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Padres { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Alumnos { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Estados { get; set; } = new List<SelectListItem>
        {
            new SelectListItem { Value = "Presente", Text = "Presente" },
            new SelectListItem { Value = "Ausente", Text = "Ausente" },
            new SelectListItem { Value = "Justificado", Text = "Justificado" }
        };
    }
}
