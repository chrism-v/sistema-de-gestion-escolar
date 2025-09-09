using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace SistemaGestionEscolar.Models.ViewModels
{
    public class RegistroAsistenciaViewModel
    {
        [Required]
        [Display(Name = "Evento")]
        public int EventoId { get; set; }

        public string EventoNombre { get; set; }
        public DateTime EventoFecha { get; set; }
        public string EventoLugar { get; set; }

        public List<SelectListItem> Eventos { get; set; } = new List<SelectListItem>();
        public List<RegistroAsistenciaDetalleDto> DetallesAsistencia { get; set; } = new List<RegistroAsistenciaDetalleDto>();
    }
}
