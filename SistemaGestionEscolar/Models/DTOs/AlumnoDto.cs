namespace SistemaGestionEscolar.Models.DTOs
{
    public class AlumnoDto
    {
        public int Id { get; set; }
        public string Carnet { get; set; }
        public string NombreCompleto { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public int Edad { get; set; }
        public string NivelNombre { get; set; }
        public string SeccionNombre { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaRegistro { get; set; }
    }

    public class AlumnoAsociadoDto
    {
        public int AlumnoId { get; set; }
        public string Carnet { get; set; }
        public string NombreCompleto { get; set; }
        public string NivelNombre { get; set; }
        public string SeccionNombre { get; set; }
        public string Parentesco { get; set; }
        public bool Principal { get; set; }
    }
}
