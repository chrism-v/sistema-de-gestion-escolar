using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaGestionEscolar.Models.Entities
{
    public class BitacoraConsulta
    {
        public int Id { get; set; }

        public int UsuarioId { get; set; }

        [Required]
        public string Descripcion { get; set; }

        public string Parametros { get; set; } // JSON con los filtros utilizados

        public DateTime FechaHora { get; set; } = DateTime.Now;

        // Navegación
        [ForeignKey("UsuarioId")]
        public virtual Usuario Usuario { get; set; }
    }
}
