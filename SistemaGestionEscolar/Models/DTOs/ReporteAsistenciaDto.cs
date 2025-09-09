namespace SistemaGestionEscolar.Models.DTOs
{
    public class ReporteAsistenciaDto
    {
        public int AsistenciaId { get; set; }
        public string EventoNombre { get; set; }
        public DateTime EventoFecha { get; set; }
        public string EventoLugar { get; set; }
        public string TipoEventoNombre { get; set; }
        public string PadreNombre { get; set; }
        public string PadreDto { get; set; }
        public string AlumnoNombre { get; set; }
        public string AlumnoCarnet { get; set; }
        public string NivelNombre { get; set; }
        public string SeccionNombre { get; set; }
        public string Estado { get; set; }
        public string Observaciones { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string RegistradoPor { get; set; }
    }

    public class ReporteEstadisticasDto
    {
        public int TotalRegistros { get; set; }
        public int TotalPresentes { get; set; }
        public int TotalAusentes { get; set; }
        public int TotalJustificados { get; set; }
        public double PorcentajePresentes { get; set; }
        public double PorcentajeAusentes { get; set; }
        public double PorcentajeJustificados { get; set; }
    }
}
