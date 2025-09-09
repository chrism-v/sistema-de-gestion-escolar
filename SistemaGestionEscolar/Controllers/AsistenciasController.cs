using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaGestionEscolar.Data;
using SistemaGestionEscolar.Services;
using SistemaGestionEscolar.Models.ViewModels;

namespace SistemaGestionEscolar.Controllers
{
    [Authorize]
    public class AsistenciasController : Controller
    {
        private readonly IAsistenciaService _asistenciaService;
        private readonly ApplicationDbContext _context;
        private readonly IBitacoraService _bitacoraService;

        public AsistenciasController(IAsistenciaService asistenciaService,
            ApplicationDbContext context,
            IBitacoraService bitacoraService)
        {
            _asistenciaService = asistenciaService;
            _context = context;
            _bitacoraService = bitacoraService;
        }

        public async Task<IActionResult> Index(int? eventoId)
        {
            ViewBag.Eventos = await GetEventosSelectList();

            if (!eventoId.HasValue)
                return View(new List<AsistenciaViewModel>());

            var asistencias = await _asistenciaService.GetAsistenciasByEventoAsync(eventoId.Value);

            await _bitacoraService.RegistrarConsultaAsync(
                GetCurrentUserId(),
                "Consulta asistencias por evento",
                new { EventoId = eventoId }
            );

            ViewBag.EventoSeleccionado = eventoId;
            return View(asistencias);
        }

        [HttpGet]
        public async Task<IActionResult> Registro(int? eventoId)
        {
            ViewBag.Eventos = await GetEventosSelectList();

            if (!eventoId.HasValue)
                return View(new RegistroAsistenciaViewModel());

            var modelo = await _asistenciaService.GetRegistroAsistenciaByEventoAsync(eventoId.Value);
            if (modelo == null)
                return NotFound("Evento no encontrado");

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registro(RegistroAsistenciaViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Eventos = await GetEventosSelectList();
                return View(model);
            }

            var resultado = await _asistenciaService.RegistrarAsistenciasMasivasAsync(
                model.EventoId,
                model.DetallesAsistencia,
                GetCurrentUserId()
            );

            if (resultado)
            {
                await _bitacoraService.RegistrarConsultaAsync(
                    GetCurrentUserId(),
                    $"Registro masivo de asistencias para evento: {model.EventoNombre}",
                    new
                    {
                        EventoId = model.EventoId,
                        TotalRegistros = model.DetallesAsistencia.Count
                    }
                );

                TempData["Success"] = "Asistencias registradas exitosamente";
                return RedirectToAction(nameof(Index), new { eventoId = model.EventoId });
            }

            ModelState.AddModelError("", "Error al registrar las asistencias");
            ViewBag.Eventos = await GetEventosSelectList();
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Consulta()
        {
            var model = new ReporteViewModel();
            await LoadReporteSelectLists(model);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Consulta(ReporteViewModel model)
        {
            await LoadReporteSelectLists(model);

            if (!ModelState.IsValid)
                return View(model);

            var resultados = await _asistenciaService.GetReporteAsistenciasAsync(model);
            model.Resultados = resultados.ToList();

            // Calcular estadísticas
            var totalRegistros = model.Resultados.Count;
            model.Estadisticas = new Models.DTOs.ReporteEstadisticasDto
            {
                TotalRegistros = totalRegistros,
                TotalPresentes = model.Resultados.Count(r => r.Estado == "Presente"),
                TotalAusentes = model.Resultados.Count(r => r.Estado == "Ausente"),
                TotalJustificados = model.Resultados.Count(r => r.Estado == "Justificado")
            };

            if (totalRegistros > 0)
            {
                model.Estadisticas.PorcentajePresentes = (double)model.Estadisticas.TotalPresentes / totalRegistros * 100;
                model.Estadisticas.PorcentajeAusentes = (double)model.Estadisticas.TotalAusentes / totalRegistros * 100;
                model.Estadisticas.PorcentajeJustificados = (double)model.Estadisticas.TotalJustificados / totalRegistros * 100;
            }

            await _bitacoraService.RegistrarConsultaAsync(
                GetCurrentUserId(),
                "Consulta reporte de asistencias",
                new
                {
                    FechaInicio = model.FechaInicio,
                    FechaFin = model.FechaFin,
                    EventoId = model.EventoId,
                    NivelId = model.NivelId,
                    SeccionId = model.SeccionId,
                    Estado = model.Estado,
                    CarnetAlumno = model.CarnetAlumno,
                    DuiPadre = model.DuiPadre,
                    ResultadosEncontrados = totalRegistros
                }
            );

            return View(model);
        }

        private async Task<List<SelectListItem>> GetEventosSelectList()
        {
            return await _context.Eventos
                .Where(e => e.Activo)
                .OrderByDescending(e => e.Fecha)
                .Select(e => new SelectListItem
                {
                    Value = e.Id.ToString(),
                    Text = $"{e.Nombre} - {e.Fecha:dd/MM/yyyy}"
                })
                .ToListAsync();
        }

        private async Task LoadReporteSelectLists(ReporteViewModel model)
        {
            model.Eventos = await _context.Eventos
                .Where(e => e.Activo)
                .OrderByDescending(e => e.Fecha)
                .Select(e => new SelectListItem
                {
                    Value = e.Id.ToString(),
                    Text = $"{e.Nombre} - {e.Fecha:dd/MM/yyyy}"
                })
                .ToListAsync();

            model.Niveles = await _context.NivelesEducativos
                .Where(n => n.Activo)
                .Select(n => new SelectListItem { Value = n.Id.ToString(), Text = n.Nombre })
                .ToListAsync();

            model.Secciones = await _context.Secciones
                .Where(s => s.Activo)
                .Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = $"{s.Nivel.Nombre} - {s.Nombre}"
                })
                .ToListAsync();

            // Agregar opción "Todos" al inicio
            model.Eventos.Insert(0, new SelectListItem { Value = "", Text = "-- Todos los Eventos --" });
            model.Niveles.Insert(0, new SelectListItem { Value = "", Text = "-- Todos los Niveles --" });
            model.Secciones.Insert(0, new SelectListItem { Value = "", Text = "-- Todas las Secciones --" });
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            return int.TryParse(userIdClaim, out int userId) ? userId : 0;
        }
    }
}
