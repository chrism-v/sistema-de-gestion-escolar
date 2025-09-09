using Microsoft.EntityFrameworkCore;
using SistemaGestionEscolar.Data;
using SistemaGestionEscolar.Models.Entities;
using SistemaGestionEscolar.Models.ViewModels;
using SistemaGestionEscolar.Models.DTOs;
using System.Text.Json;

namespace SistemaGestionEscolar.Services
{
    public class AsistenciaService : IAsistenciaService
    {
        private readonly ApplicationDbContext _context;

        public AsistenciaService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<AsistenciaViewModel>> GetAsistenciasByEventoAsync(int eventoId)
        {
            return await _context.Asistencias
                .Where(a => a.EventoId == eventoId)
                .Include(a => a.Evento)
                .Include(a => a.Padre)
                .Include(a => a.Alumno)
                    .ThenInclude(al => al.Nivel)
                .Include(a => a.Alumno)
                    .ThenInclude(al => al.Seccion)
                .Include(a => a.RegistradoPorUsuario)
                .Select(a => new AsistenciaViewModel
                {
                    Id = a.Id,
                    EventoId = a.EventoId,
                    EventoNombre = a.Evento.Nombre,
                    EventoFecha = a.Evento.Fecha,
                    PadreId = a.PadreId,
                    PadreNombre = a.Padre.Nombres + " " + a.Padre.Apellidos,
                    AlumnoId = a.AlumnoId,
                    AlumnoNombre = a.Alumno.Nombres + " " + a.Alumno.Apellidos,
                    AlumnoCarnet = a.Alumno.Carnet,
                    Estado = a.Estado,
                    Observaciones = a.Observaciones,
                    FechaRegistro = a.FechaRegistro,
                    RegistradoPorNombre = a.RegistradoPorUsuario.NombreUsuario
                })
                .OrderBy(a => a.AlumnoCarnet)
                .ToListAsync();
        }

        public async Task<bool> RegistrarAsistenciaAsync(int eventoId, int padreId, int alumnoId, string estado, string observaciones, int registradoPor)
        {
            try
            {
                // Verificar si ya existe el registro
                var existeAsistencia = await _context.Asistencias
                    .AnyAsync(a => a.EventoId == eventoId && a.PadreId == padreId && a.AlumnoId == alumnoId);

                if (existeAsistencia) return false;

                var asistencia = new Asistencia
                {
                    EventoId = eventoId,
                    PadreId = padreId,
                    AlumnoId = alumnoId,
                    Estado = estado,
                    Observaciones = observaciones,
                    FechaRegistro = DateTime.Now,
                    RegistradoPor = registradoPor
                };

                await _context.Asistencias.AddAsync(asistencia);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ActualizarAsistenciaAsync(int asistenciaId, string estado, string observaciones)
        {
            try
            {
                var asistencia = await _context.Asistencias.FindAsync(asistenciaId);
                if (asistencia == null) return false;

                asistencia.Estado = estado;
                asistencia.Observaciones = observaciones;

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<RegistroAsistenciaViewModel> GetRegistroAsistenciaByEventoAsync(int eventoId)
        {
            var evento = await _context.Eventos
                .Include(e => e.TipoEvento)
                .FirstOrDefaultAsync(e => e.Id == eventoId);

            if (evento == null) return null;

            var viewModel = new RegistroAsistenciaViewModel
            {
                EventoId = eventoId,
                EventoNombre = evento.Nombre,
                EventoFecha = evento.Fecha,
                EventoLugar = evento.Lugar
            };

            // Obtener todas las relaciones padre-alumno que podrían asistir al evento
            var query = _context.PadreAlumnos
                .Include(pa => pa.Padre)
                .Include(pa => pa.Alumno)
                    .ThenInclude(a => a.Nivel)
                .Include(pa => pa.Alumno)
                    .ThenInclude(a => a.Seccion)
                .Where(pa => pa.Padre.Activo && pa.Alumno.Activo);

            // Filtrar por nivel y sección si el evento es específico
            if (evento.NivelId.HasValue)
                query = query.Where(pa => pa.Alumno.NivelId == evento.NivelId.Value);

            if (evento.SeccionId.HasValue)
                query = query.Where(pa => pa.Alumno.SeccionId == evento.SeccionId.Value);

            var padreAlumnos = await query.ToListAsync();

            // Obtener asistencias ya registradas para este evento
            var asistenciasExistentes = await _context.Asistencias
                .Where(a => a.EventoId == eventoId)
                .ToListAsync();

            viewModel.DetallesAsistencia = padreAlumnos
                .Select(pa =>
                {
                    var asistenciaExistente = asistenciasExistentes
                        .FirstOrDefault(a => a.PadreId == pa.PadreId && a.AlumnoId == pa.AlumnoId);

                    return new RegistroAsistenciaDetalleDto
                    {
                        PadreId = pa.PadreId,
                        PadreNombre = pa.Padre.NombreCompleto,
                        PadreDui = pa.Padre.Dui,
                        AlumnoId = pa.AlumnoId,
                        AlumnoNombre = pa.Alumno.NombreCompleto,
                        AlumnoCarnet = pa.Alumno.Carnet,
                        NivelNombre = pa.Alumno.Nivel.Nombre,
                        SeccionNombre = pa.Alumno.Seccion.Nombre,
                        Estado = asistenciaExistente?.Estado ?? "Ausente",
                        Observaciones = asistenciaExistente?.Observaciones ?? "",
                        YaRegistrado = asistenciaExistente != null
                    };
                })
                .OrderBy(d => d.AlumnoCarnet)
                .ToList();

            return viewModel;
        }

        public async Task<bool> RegistrarAsistenciasMasivasAsync(int eventoId, List<RegistroAsistenciaDetalleDto> asistencias, int registradoPor)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                foreach (var detalle in asistencias)
                {
                    // Verificar si ya existe
                    var existeAsistencia = await _context.Asistencias
                        .FirstOrDefaultAsync(a => a.EventoId == eventoId &&
                                                  a.PadreId == detalle.PadreId &&
                                                  a.AlumnoId == detalle.AlumnoId);

                    if (existeAsistencia != null)
                    {
                        // Actualizar existente
                        existeAsistencia.Estado = detalle.Estado;
                        existeAsistencia.Observaciones = detalle.Observaciones;
                    }
                    else
                    {
                        // Crear nueva
                        var nuevaAsistencia = new Asistencia
                        {
                            EventoId = eventoId,
                            PadreId = detalle.PadreId,
                            AlumnoId = detalle.AlumnoId,
                            Estado = detalle.Estado,
                            Observaciones = detalle.Observaciones,
                            FechaRegistro = DateTime.Now,
                            RegistradoPor = registradoPor
                        };

                        await _context.Asistencias.AddAsync(nuevaAsistencia);
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                return false;
            }
        }

        public async Task<IEnumerable<ReporteAsistenciaDto>> GetReporteAsistenciasAsync(ReporteViewModel filtros)
        {
            var query = _context.Asistencias
                .Include(a => a.Evento)
                    .ThenInclude(e => e.TipoEvento)
                .Include(a => a.Padre)
                .Include(a => a.Alumno)
                    .ThenInclude(al => al.Nivel)
                .Include(a => a.Alumno)
                    .ThenInclude(al => al.Seccion)
                .Include(a => a.RegistradoPorUsuario)
                .AsQueryable();

            // Aplicar filtros
            if (filtros.FechaInicio.HasValue)
                query = query.Where(a => a.Evento.Fecha >= filtros.FechaInicio.Value);

            if (filtros.FechaFin.HasValue)
                query = query.Where(a => a.Evento.Fecha <= filtros.FechaFin.Value);

            if (filtros.EventoId.HasValue)
                query = query.Where(a => a.EventoId == filtros.EventoId.Value);

            if (filtros.NivelId.HasValue)
                query = query.Where(a => a.Alumno.NivelId == filtros.NivelId.Value);

            if (filtros.SeccionId.HasValue)
                query = query.Where(a => a.Alumno.SeccionId == filtros.SeccionId.Value);

            if (!string.IsNullOrEmpty(filtros.Estado))
                query = query.Where(a => a.Estado == filtros.Estado);

            if (!string.IsNullOrEmpty(filtros.CarnetAlumno))
                query = query.Where(a => a.Alumno.Carnet.Contains(filtros.CarnetAlumno));

            if (!string.IsNullOrEmpty(filtros.DuiPadre))
                query = query.Where(a => a.Padre.Dui.Contains(filtros.DuiPadre));

            return await query
                .Select(a => new ReporteAsistenciaDto
                {
                    AsistenciaId = a.Id,
                    EventoNombre = a.Evento.Nombre,
                    EventoFecha = a.Evento.Fecha,
                    EventoLugar = a.Evento.Lugar,
                    TipoEventoNombre = a.Evento.TipoEvento.Nombre,
                    PadreNombre = a.Padre.Nombres + " " + a.Padre.Apellidos,
                    PadreDto = a.Padre.Dui,
                    AlumnoNombre = a.Alumno.Nombres + " " + a.Alumno.Apellidos,
                    AlumnoCarnet = a.Alumno.Carnet,
                    NivelNombre = a.Alumno.Nivel.Nombre,
                    SeccionNombre = a.Alumno.Seccion.Nombre,
                    Estado = a.Estado,
                    Observaciones = a.Observaciones,
                    FechaRegistro = a.FechaRegistro,
                    RegistradoPor = a.RegistradoPorUsuario.NombreUsuario
                })
                .OrderBy(r => r.EventoFecha)
                .ThenBy(r => r.AlumnoCarnet)
                .ToListAsync();
        }
    }
}
