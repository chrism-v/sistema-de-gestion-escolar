using SistemaGestionEscolar.Models.DTOs;

namespace SistemaGestionEscolar.Services
{
    public interface IBitacoraService
    {
        Task RegistrarConsultaAsync(int usuarioId, string descripcion, object parametros = null);
        Task<IEnumerable<BitacoraConsultaDto>> GetConsultasAsync(int? usuarioId = null, DateTime? fechaInicio = null, DateTime? fechaFin = null);
        Task<IEnumerable<BitacoraSesionDto>> GetSesionesAsync(int? usuarioId = null, DateTime? fechaInicio = null, DateTime? fechaFin = null);
    }

    public class BitacoraConsultaDto
    {
        public int Id { get; set; }
        public string UsuarioNombre { get; set; }
        public string Descripcion { get; set; }
        public string Parametros { get; set; }
        public DateTime FechaHora { get; set; }
    }

    public class BitacoraSesionDto
    {
        public int Id { get; set; }
        public string UsuarioNombre { get; set; }
        public string Accion { get; set; }
        public string IpAddress { get; set; }
        public DateTime FechaHora { get; set; }
    }
}
