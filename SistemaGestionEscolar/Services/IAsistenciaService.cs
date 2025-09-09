using SistemaGestionEscolar.Models.ViewModels;
using SistemaGestionEscolar.Models.DTOs;

namespace SistemaGestionEscolar.Services
{
    public interface IAsistenciaService
    {
        Task<IEnumerable<AsistenciaViewModel>> GetAsistenciasByEventoAsync(int eventoId);
        Task<bool> RegistrarAsistenciaAsync(int eventoId, int padreId, int alumnoId, string estado, string observaciones, int registradoPor);
        Task<bool> ActualizarAsistenciaAsync(int asistenciaId, string estado, string observaciones);
        Task<RegistroAsistenciaViewModel> GetRegistroAsistenciaByEventoAsync(int eventoId);
        Task<bool> RegistrarAsistenciasMasivasAsync(int eventoId, List<RegistroAsistenciaDetalleDto> asistencias, int registradoPor);
        Task<IEnumerable<ReporteAsistenciaDto>> GetReporteAsistenciasAsync(ReporteViewModel filtros);
    }
}
