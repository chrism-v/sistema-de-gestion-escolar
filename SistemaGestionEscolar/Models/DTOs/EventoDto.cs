namespace SistemaGestionEscolar.Models.DTOs
{
    public class EventoDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan? HoraFin { get; set; }
        public string Lugar { get; set; }
        public string TipoEventoNombre { get; set; }
        public string NivelNombre { get; set; }
        public string SeccionNombre { get; set; }
        public bool Obligatorio { get; set; }
        public bool Activo { get; set; }
        public int TotalAsistencias { get; set; }
        public int TotalPresentes { get; set; }
        public double PorcentajeAsistencia { get; set; }
    }
}
