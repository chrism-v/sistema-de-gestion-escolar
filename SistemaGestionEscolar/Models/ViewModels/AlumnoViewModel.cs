using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace SistemaGestionEscolar.Models.ViewModels
{
    public class AlumnoViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El carnet es requerido")]
        [Display(Name = "Carnet")]
        [StringLength(20)]
        public string Carnet { get; set; }

        [Required(ErrorMessage = "Los nombres son requeridos")]
        [Display(Name = "Nombres")]
        [StringLength(100)]
        public string Nombres { get; set; }

        [Required(ErrorMessage = "Los apellidos son requeridos")]
        [Display(Name = "Apellidos")]
        [StringLength(100)]
        public string Apellidos { get; set; }

        [Required(ErrorMessage = "La fecha de nacimiento es requerida")]
        [Display(Name = "Fecha de Nacimiento")]
        [DataType(DataType.Date)]
        public DateTime FechaNacimiento { get; set; }

        [Required(ErrorMessage = "Seleccione un nivel educativo")]
        [Display(Name = "Nivel Educativo")]
        public int NivelId { get; set; }

        [Required(ErrorMessage = "Seleccione una sección")]
        [Display(Name = "Sección")]
        public int SeccionId { get; set; }

        [Display(Name = "Activo")]
        public bool Activo { get; set; } = true;

        // Para mostrar información
        public string NombreCompleto => $"{Nombres} {Apellidos}";
        public string NivelNombre { get; set; }
        public string SeccionNombre { get; set; }
        public int Edad { get; set; }

        // Para los dropdowns
        public List<SelectListItem> Niveles { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Secciones { get; set; } = new List<SelectListItem>();

        // Padres asociados
        public List<PadreAsociadoDto> PadresAsociados { get; set; } = new List<PadreAsociadoDto>();
    }
}
