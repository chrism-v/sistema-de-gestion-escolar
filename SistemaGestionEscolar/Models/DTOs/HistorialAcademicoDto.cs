namespace SistemaGestionEscolar.Models.DTOs
{
    public class HistorialAcademicoDto
    {
        public int Id { get; set; }
        public string AlumnoNombre { get; set; }
        public string AlumnoCarnet { get; set; }
        public int Ano { get; set; }
        public string NivelNombre { get; set; }
        public string SeccionNombre { get; set; }
        public decimal? PromedioFinal { get; set; }
        public string Estado { get; set; }
        public string Observaciones { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}
