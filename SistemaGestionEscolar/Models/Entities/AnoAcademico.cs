using System.ComponentModel.DataAnnotations;

namespace SistemaGestionEscolar.Models.Entities
{
    public class AnoAcademico
    {
        public int Id { get; set; }

        [Required]
        public int Ano { get; set; }

        [Required]
        public DateTime FechaInicio { get; set; }

        [Required]
        public DateTime FechaFin { get; set; }

        public bool Activo { get; set; } = false;

        // Navegación
        public virtual ICollection<HistorialAcademico> HistorialesAcademicos { get; set; }
    }
}

