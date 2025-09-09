using SistemaGestionEscolar.Models.Entities;
using SistemaGestionEscolar.Models.ViewModels;

namespace SistemaGestionEscolar.Services
{
    public interface IAuthService
    {
        Task<Usuario> ValidateUserAsync(string nombreUsuario, string password);
        Task<bool> CreateUserAsync(Usuario usuario, string password);
        Task RegistrarBitacoraSesionAsync(int usuarioId, string accion, string ipAddress, string userAgent);
        Task<bool> CambiarPasswordAsync(int usuarioId, string passwordActual, string passwordNueva);
        string HashPassword(string password);
        bool VerifyPassword(string password, string hashedPassword);
    }
}
