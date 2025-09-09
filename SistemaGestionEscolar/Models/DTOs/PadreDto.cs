namespace SistemaGestionEscolar.Models.DTOs
{
    public class PadreDto
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; }
        public string Dui { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaRegistro { get; set; }
        public int TotalAlumnos { get; set; }
    }

    public class PadreAsociadoDto
    {
        public int PadreId { get; set; }
        public string NombreCompleto { get; set; }
        public string Dui { get; set; }
        public string Telefono { get; set; }
        public string Parentesco { get; set; }
        public bool Principal { get; set; }
    }
}
