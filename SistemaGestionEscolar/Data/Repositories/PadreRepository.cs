using Microsoft.EntityFrameworkCore;
using SistemaGestionEscolar.Models.Entities;
using SistemaGestionEscolar.Models.DTOs;

namespace SistemaGestionEscolar.Data.Repositories
{
    public class PadreRepository : Repository<Padre>, IPadreRepository
    {
        public PadreRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<PadreDto>> GetPadresWithDetailsAsync()
        {
            return await _context.Padres
                .Where(p => p.Activo)
                .Select(p => new PadreDto
                {
                    Id = p.Id,
                    NombreCompleto = p.Nombres + " " + p.Apellidos,
                    Dui = p.Dui,
                    Telefono = p.Telefono,
                    Email = p.Email,
                    Activo = p.Activo,
                    FechaRegistro = p.FechaRegistro,
                    TotalAlumnos = p.PadreAlumnos.Count(pa => pa.Alumno.Activo)
                })
                .OrderBy(p => p.NombreCompleto)
                .ToListAsync();
        }

        public async Task<Padre> GetPadreWithAlumnosAsync(int padreId)
        {
            return await _context.Padres
                .Include(p => p.PadreAlumnos)
                    .ThenInclude(pa => pa.Alumno)
                        .ThenInclude(a => a.Nivel)
                .Include(p => p.PadreAlumnos)
                    .ThenInclude(pa => pa.Alumno)
                        .ThenInclude(a => a.Seccion)
                .FirstOrDefaultAsync(p => p.Id == padreId);
        }

        public async Task<bool> ExistsDuiAsync(string dui, int? excludeId = null)
        {
            var query = _context.Padres.Where(p => p.Dui == dui);
            if (excludeId.HasValue)
                query = query.Where(p => p.Id != excludeId.Value);

            return await query.AnyAsync();
        }

        public async Task<IEnumerable<Padre>> GetPadresByAlumnoIdAsync(int alumnoId)
        {
            return await _context.Padres
                .Where(p => p.PadreAlumnos.Any(pa => pa.AlumnoId == alumnoId) && p.Activo)
                .ToListAsync();
        }
    }
}
