using Microsoft.EntityFrameworkCore;
using SistemaGestionEscolar.Models.Entities;
using SistemaGestionEscolar.Models.DTOs;

namespace SistemaGestionEscolar.Data.Repositories
{
    public class EventoRepository : Repository<Evento>, IEventoRepository
    {
        public EventoRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<EventoDto>> GetEventosWithDetailsAsync(DateTime? fechaInicio = null, DateTime? fechaFin = null)
        {
            var query = _context.Eventos
                .Where(e => e.Activo);

            if (fechaInicio.HasValue)
                query = query.Where(e => e.Fecha >= fechaInicio.Value);

            if (fechaFin.HasValue)
                query = query.Where(e => e.Fecha <= fechaFin.Value);

            return await query
                .Select(e => new EventoDto
                {
                    Id = e.Id,
                    Nombre = e.Nombre,
                    Descripcion = e.Descripcion,
                    Fecha = e.Fecha,
                    HoraInicio = e.HoraInicio,
                    HoraFin = e.HoraFin,
                    Lugar = e.Lugar,
                    TipoEventoNombre = e.TipoEvento.Nombre,
                    NivelNombre = e.Nivel.Nombre,
                    SeccionNombre = e.Seccion.Nombre,
                    Obligatorio = e.Obligatorio,
                    Activo = e.Activo,
                    TotalAsistencias = e.Asistencias.Count(),
                    TotalPresentes = e.Asistencias.Count(a => a.Estado == "Presente"),
                    PorcentajeAsistencia = e.Asistencias.Any() ?
                        (double)e.Asistencias.Count(a => a.Estado == "Presente") / e.Asistencias.Count() * 100 : 0
                })
                .OrderBy(e => e.Fecha)
                .ThenBy(e => e.HoraInicio)
                .ToListAsync();
        }

        public async Task<Evento> GetEventoWithDetailsAsync(int eventoId)
        {
            return await _context.Eventos
                .Include(e => e.TipoEvento)
                .Include(e => e.Nivel)
                .Include(e => e.Seccion)
                .Include(e => e.Asistencias)
                    .ThenInclude(a => a.Padre)
                .Include(e => e.Asistencias)
                    .ThenInclude(a => a.Alumno)
                .FirstOrDefaultAsync(e => e.Id == eventoId);
        }

        public async Task<IEnumerable<Evento>> GetEventosActivosAsync()
        {
            return await _context.Eventos
                .Include(e => e.TipoEvento)
                .Include(e => e.Nivel)
                .Include(e => e.Seccion)
                .Where(e => e.Activo)
                .OrderBy(e => e.Fecha)
                .ThenBy(e => e.HoraInicio)
                .ToListAsync();
        }

        public async Task<IEnumerable<Evento>> GetEventosByFechaAsync(DateTime fecha)
        {
            return await _context.Eventos
                .Include(e => e.TipoEvento)
                .Where(e => e.Activo && e.Fecha.Date == fecha.Date)
                .OrderBy(e => e.HoraInicio)
                .ToListAsync();
        }
    }
}
