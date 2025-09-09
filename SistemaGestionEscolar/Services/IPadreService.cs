using SistemaGestionEscolar.Models.Entities;
using SistemaGestionEscolar.Models.ViewModels;
using SistemaGestionEscolar.Models.DTOs;

namespace SistemaGestionEscolar.Services
{
    public interface IPadreService
    {
        Task<IEnumerable<PadreDto>> GetAllPadresAsync();
        Task<PadreViewModel> GetPadreByIdAsync(int id);
        Task<bool> CreatePadreAsync(PadreViewModel model);
        Task<bool> UpdatePadreAsync(PadreViewModel model);
        Task<bool> DeletePadreAsync(int id);
        Task<bool> ExistsDuiAsync(string dui, int? excludeId = null);
        Task<bool> AsociarPadreAlumnoAsync(int padreId, int alumnoId, string parentesco, bool principal = false);
        Task<bool> DesasociarPadreAlumnoAsync(int padreId, int alumnoId);
    }
}
