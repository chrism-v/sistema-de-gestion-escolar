using Microsoft.EntityFrameworkCore;
using SistemaGestionEscolar.Data;
using SistemaGestionEscolar.Models.Entities;
using BCrypt.Net;

namespace SistemaGestionEscolar.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;

        public AuthService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Usuario> ValidateUserAsync(string nombreUsuario, string password)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario && u.Activo);

            if (usuario != null && VerifyPassword(password, usuario.PasswordHash))
            {
                return usuario;
            }

            return null;
        }

        public async Task<bool> CreateUserAsync(Usuario usuario, string password)
        {
            try
            {
                usuario.PasswordHash = HashPassword(password);
                await _context.Usuarios.AddAsync(usuario);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task RegistrarBitacoraSesionAsync(int usuarioId, string accion, string ipAddress, string userAgent)
        {
            var bitacora = new BitacoraSesion
            {
                UsuarioId = usuarioId,
                Accion = accion,
                IpAddress = ipAddress,
                UserAgent = userAgent,
                FechaHora = DateTime.Now
            };

            await _context.BitacoraSesiones.AddAsync(bitacora);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> CambiarPasswordAsync(int usuarioId, string passwordActual, string passwordNueva)
        {
            var usuario = await _context.Usuarios.FindAsync(usuarioId);
            if (usuario == null || !VerifyPassword(passwordActual, usuario.PasswordHash))
                return false;

            usuario.PasswordHash = HashPassword(passwordNueva);
            usuario.FechaActualizacion = DateTime.Now;
            await _context.SaveChangesAsync();
            return true;
        }

        public string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public bool VerifyPassword(string password, string hashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }
    }
}
