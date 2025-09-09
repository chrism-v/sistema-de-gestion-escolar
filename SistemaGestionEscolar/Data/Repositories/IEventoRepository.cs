using SistemaGestionEscolar.Models.Entities;
using SistemaGestionEscolar.Models.DTOs;

namespace SistemaGestionEscolar.Data.Repositories
{
    public interface IEventoRepository : IRepository<Evento>
    {
        Task<IEnumerable<EventoDto>> GetEventosWithDetailsAsync(DateTime? fechaInicio = null, DateTime? fechaFin = null);
        Task<Evento> GetEventoWithDetailsAsync(int eventoId);
        Task<IEnumerable<Evento>> GetEventosActivosAsync();
        Task<IEnumerable<Evento>> GetEventosByFechaAsync(DateTime fecha);
    }
}
