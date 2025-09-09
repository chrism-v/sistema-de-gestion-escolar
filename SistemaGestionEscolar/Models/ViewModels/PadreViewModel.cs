using System.ComponentModel.DataAnnotations;

namespace SistemaGestionEscolar.Models.ViewModels
{
    public class PadreViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Los nombres son requeridos")]
        [Display(Name = "Nombres")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres")]
        public string Nombres { get; set; }

        [Required(ErrorMessage = "Los apellidos son requeridos")]
        [Display(Name = "Apellidos")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres")]
        public string Apellidos { get; set; }

        [Required(ErrorMessage = "El DUI es requerido")]
        [Display(Name = "DUI")]
        [StringLength(10, ErrorMessage = "El DUI debe tener formato 00000000-0")]
        [RegularExpression(@"^\d{8}-\d{1}$", ErrorMessage = "Formato de DUI inválido (00000000-0)")]
        public string Dui { get; set; }

        [Display(Name = "Teléfono")]
        [StringLength(15)]
        [Phone(ErrorMessage = "Formato de teléfono inválido")]
        public string Telefono { get; set; }

        [Display(Name = "Email")]
        [StringLength(100)]
        [EmailAddress(ErrorMessage = "Formato de email inválido")]
        public string Email { get; set; }

        [Display(Name = "Dirección")]
        [StringLength(500)]
        public string Direccion { get; set; }

        [Display(Name = "Activo")]
        public bool Activo { get; set; } = true;

        // Para mostrar información adicional
        public string NombreCompleto => $"{Nombres} {Apellidos}";
        public DateTime FechaRegistro { get; set; }
        public List<AlumnoAsociadoDto> AlumnosAsociados { get; set; } = new List<AlumnoAsociadoDto>();
    }
}
