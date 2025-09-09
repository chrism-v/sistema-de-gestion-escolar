using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaGestionEscolar.Services;
using SistemaGestionEscolar.Models.ViewModels;

namespace SistemaGestionEscolar.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IAsistenciaService _asistenciaService;
        private readonly IBitacoraService _bitacoraService;

        public HomeController(IAsistenciaService asistenciaService, IBitacoraService bitacoraService)
        {
            _asistenciaService = asistenciaService;
            _bitacoraService = bitacoraService;
        }

        public async Task<IActionResult> Index()
        {
            // Dashboard con estadísticas básicas
            var model = new DashboardViewModel
            {
                FechaActual = DateTime.Now,
                // Aquí podrías agregar más estadísticas
            };

            await _bitacoraService.RegistrarConsultaAsync(
                GetCurrentUserId(),
                "Acceso al dashboard principal"
            );

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            return int.TryParse(userIdClaim, out int userId) ? userId : 0;
        }
    }

    public class DashboardViewModel
    {
        public DateTime FechaActual { get; set; }
        public int TotalEventosHoy { get; set; }
        public int TotalAsistenciasHoy { get; set; }
        public double PorcentajeAsistenciaGeneral { get; set; }
    }
}
