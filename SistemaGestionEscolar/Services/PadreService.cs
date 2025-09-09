using SistemaGestionEscolar.Data;
using SistemaGestionEscolar.Data.Repositories;
using SistemaGestionEscolar.Models.Entities;
using SistemaGestionEscolar.Models.ViewModels;
using SistemaGestionEscolar.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace SistemaGestionEscolar.Services
{
    public class PadreService : IPadreService
    {
        private readonly ApplicationDbContext _context;
        private readonly IPadreRepository _padreRepository;

        public PadreService(ApplicationDbContext context, IPadreRepository padreRepository)
        {
            _context = context;
            _padreRepository = padreRepository;
        }

        public async Task<IEnumerable<PadreDto>> GetAllPadresAsync()
        {
            return await _padreRepository.GetPadresWithDetailsAsync();
        }

        public async Task<PadreViewModel> GetPadreByIdAsync(int id)
        {
            var padre = await _padreRepository.GetPadreWithAlumnosAsync(id);
            if (padre == null) return null;

            return new PadreViewModel
            {
                Id = padre.Id,
                Nombres = padre.Nombres,
                Apellidos = padre.Apellidos,
                Dui = padre.Dui,
                Telefono = padre.Telefono,
                Email = padre.Email,
                Direccion = padre.Direccion,
                Activo = padre.Activo,
                FechaRegistro = padre.FechaRegistro,
                AlumnosAsociados = padre.PadreAlumnos.Select(pa => new AlumnoAsociadoDto
                {
                    AlumnoId = pa.AlumnoId,
                    Carnet = pa.Alumno.Carnet,
                    NombreCompleto = pa.Alumno.NombreCompleto,
                    NivelNombre = pa.Alumno.Nivel.Nombre,
                    SeccionNombre = pa.Alumno.Seccion.Nombre,
                    Parentesco = pa.Parentesco,
                    Principal = pa.Principal
                }).ToList()
            };
        }

        public async Task<bool> CreatePadreAsync(PadreViewModel model)
        {
            try
            {
                var padre = new Padre
                {
                    Nombres = model.Nombres,
                    Apellidos = model.Apellidos,
                    Dui = model.Dui,
                    Telefono = model.Telefono,
                    Email = model.Email,
                    Direccion = model.Direccion,
                    Activo = model.Activo,
                    FechaRegistro = DateTime.Now,
                    FechaActualizacion = DateTime.Now
                };

                await _padreRepository.AddAsync(padre);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdatePadreAsync(PadreViewModel model)
        {
            try
            {
                var padre = await _padreRepository.GetByIdAsync(model.Id);
                if (padre == null) return false;

                padre.Nombres = model.Nombres;
                padre.Apellidos = model.Apellidos;
                padre.Dui = model.Dui;
                padre.Telefono = model.Telefono;
                padre.Email = model.Email;
                padre.Direccion = model.Direccion;
                padre.Activo = model.Activo;
                padre.FechaActualizacion = DateTime.Now;

                _padreRepository.Update(padre);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeletePadreAsync(int id)
        {
            try
            {
                var padre = await _padreRepository.GetByIdAsync(id);
                if (padre == null) return false;

                // En lugar de eliminar físicamente, desactivamos
                padre.Activo = false;
                padre.FechaActualizacion = DateTime.Now;

                _padreRepository.Update(padre);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ExistsDuiAsync(string dui, int? excludeId = null)
        {
            return await _padreRepository.ExistsDuiAsync(dui, excludeId);
        }

        public async Task<bool> AsociarPadreAlumnoAsync(int padreId, int alumnoId, string parentesco, bool principal = false)
        {
            try
            {
                // Verificar si ya existe la asociación
                var existeAsociacion = await _context.PadreAlumnos
                    .AnyAsync(pa => pa.PadreId == padreId && pa.AlumnoId == alumnoId);

                if (existeAsociacion) return false;

                // Si se marca como principal, desmarcar otros como principales para este alumno
                if (principal)
                {
                    var principalesExistentes = await _context.PadreAlumnos
                        .Where(pa => pa.AlumnoId == alumnoId && pa.Principal)
                        .ToListAsync();

                    foreach (var pa in principalesExistentes)
                    {
                        pa.Principal = false;
                    }
                }

                var padreAlumno = new PadreAlumno
                {
                    PadreId = padreId,
                    AlumnoId = alumnoId,
                    Parentesco = parentesco,
                    Principal = principal,
                    FechaAsignacion = DateTime.Now
                };

                await _context.PadreAlumnos.AddAsync(padreAlumno);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DesasociarPadreAlumnoAsync(int padreId, int alumnoId)
        {
            try
            {
                var padreAlumno = await _context.PadreAlumnos
                    .FirstOrDefaultAsync(pa => pa.PadreId == padreId && pa.AlumnoId == alumnoId);

                if (padreAlumno == null) return false;

                _context.PadreAlumnos.Remove(padreAlumno);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
