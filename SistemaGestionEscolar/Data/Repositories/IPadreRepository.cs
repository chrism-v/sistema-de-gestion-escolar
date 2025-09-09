using SistemaGestionEscolar.Models.Entities;
using SistemaGestionEscolar.Models.DTOs;

namespace SistemaGestionEscolar.Data.Repositories
{
    public interface IPadreRepository : IRepository<Padre>
    {
        Task<IEnumerable<PadreDto>> GetPadresWithDetailsAsync();
        Task<Padre> GetPadreWithAlumnosAsync(int padreId);
        Task<bool> ExistsDuiAsync(string dui, int? excludeId = null);
        Task<IEnumerable<Padre>> GetPadresByAlumnoIdAsync(int alumnoId);
    }
}
