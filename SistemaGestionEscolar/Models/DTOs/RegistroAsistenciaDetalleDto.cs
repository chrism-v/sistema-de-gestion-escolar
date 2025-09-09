namespace SistemaGestionEscolar.Models.DTOs
{
    public class RegistroAsistenciaDetalleDto
    {
        public int PadreId { get; set; }
        public string PadreNombre { get; set; }
        public string PadreDui { get; set; }
        public int AlumnoId { get; set; }
        public string AlumnoNombre { get; set; }
        public string AlumnoCarnet { get; set; }
        public string NivelNombre { get; set; }
        public string SeccionNombre { get; set; }
        public string Estado { get; set; }
        public string Observaciones { get; set; }
        public bool YaRegistrado { get; set; }
    }
}
