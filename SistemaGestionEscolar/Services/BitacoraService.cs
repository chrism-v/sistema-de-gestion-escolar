using Microsoft.EntityFrameworkCore;
using SistemaGestionEscolar.Data;
using SistemaGestionEscolar.Models.Entities;
using System.Text.Json;

namespace SistemaGestionEscolar.Services
{
    public class BitacoraService : IBitacoraService
    {
        private readonly ApplicationDbContext _context;

        public BitacoraService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task RegistrarConsultaAsync(int usuarioId, string descripcion, object parametros = null)
        {
            var bitacora = new BitacoraConsulta
            {
                UsuarioId = usuarioId,
                Descripcion = descripcion,
                Parametros = parametros != null ? JsonSerializer.Serialize(parametros) : null,
                FechaHora = DateTime.Now
            };

            await _context.BitacoraConsultas.AddAsync(bitacora);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<BitacoraConsultaDto>> GetConsultasAsync(int? usuarioId = null, DateTime? fechaInicio = null, DateTime? fechaFin = null)
        {
            var query = _context.BitacoraConsultas
                .Include(b => b.Usuario)
                .AsQueryable();

            if (usuarioId.HasValue)
                query = query.Where(b => b.UsuarioId == usuarioId.Value);

            if (fechaInicio.HasValue)
                query = query.Where(b => b.FechaHora >= fechaInicio.Value);

            if (fechaFin.HasValue)
                query = query.Where(b => b.FechaHora <= fechaFin.Value);

            return await query
                .Select(b => new BitacoraConsultaDto
                {
                    Id = b.Id,
                    UsuarioNombre = b.Usuario.NombreUsuario,
                    Descripcion = b.Descripcion,
                    Parametros = b.Parametros,
                    FechaHora = b.FechaHora
                })
                .OrderByDescending(b => b.FechaHora)
                .ToListAsync();
        }

        public async Task<IEnumerable<BitacoraSesionDto>> GetSesionesAsync(int? usuarioId = null, DateTime? fechaInicio = null, DateTime? fechaFin = null)
        {
            var query = _context.BitacoraSesiones
                .Include(b => b.Usuario)
                .AsQueryable();

            if (usuarioId.HasValue)
                query = query.Where(b => b.UsuarioId == usuarioId.Value);

            if (fechaInicio.HasValue)
                query = query.Where(b => b.FechaHora >= fechaInicio.Value);

            if (fechaFin.HasValue)
                query = query.Where(b => b.FechaHora <= fechaFin.Value);

            return await query
                .Select(b => new BitacoraSesionDto
                {
                    Id = b.Id,
                    UsuarioNombre = b.Usuario.NombreUsuario,
                    Accion = b.Accion,
                    IpAddress = b.IpAddress,
                    FechaHora = b.FechaHora
                })
                .OrderByDescending(b => b.FechaHora)
                .ToListAsync();
        }
    }
}
