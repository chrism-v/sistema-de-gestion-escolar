using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaGestionEscolar.Data;
using SistemaGestionEscolar.Models.ViewModels;
using SistemaGestionEscolar.Services;
using System.Reflection;

namespace SistemaGestionEscolar.Controllers
{
    [Authorize]
    public class EventosController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IBitacoraService _bitacoraService;

        public EventosController(ApplicationDbContext context, IBitacoraService bitacoraService)
        {
            _context = context;
            _bitacoraService = bitacoraService;
        }

        public async Task<IActionResult> Index(DateTime? fechaInicio, DateTime? fechaFin)
        {
            var query = _context.Eventos
                .Include(e => e.TipoEvento)
                .Include(e => e.Nivel)
                .Include(e => e.Seccion)
                .Where(e => e.Activo)
                .AsQueryable();

            if (fechaInicio.HasValue)
                query = query.Where(e => e.Fecha >= fechaInicio.Value);

            if (fechaFin.HasValue)
                query = query.Where(e => e.Fecha <= fechaFin.Value);

            var eventos = await query
                .OrderBy(e => e.Fecha)
                .ThenBy(e => e.HoraInicio)
                .ToListAsync();

            ViewBag.FechaInicio = fechaInicio?.ToString("yyyy-MM-dd");
            ViewBag.FechaFin = fechaFin?.ToString("yyyy-MM-dd");

            await _bitacoraService.RegistrarConsultaAsync(
                GetCurrentUserId(),
                "Consulta listado de eventos",
                new { FechaInicio = fechaInicio, FechaFin = fechaFin }
            );

            return View(eventos);
        }

        public async Task<IActionResult> Details(int id)
        {
            var evento = await _context.Eventos
                .Include(e => e.TipoEvento)
                .Include(e => e.Nivel)
                .Include(e => e.Seccion)
                .Include(e => e.Asistencias)
                    .ThenInclude(a => a.Padre)
                .Include(e => e.Asistencias)
                    .ThenInclude(a => a.Alumno)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (evento == null)
                return NotFound();

            await _bitacoraService.RegistrarConsultaAsync(
                GetCurrentUserId(),
                $"Consulta detalles del evento: {evento.Nombre}",
                new { EventoId = id }
            );

            return View(evento);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new EventoViewModel();
            await LoadSelectLists(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EventoViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadSelectLists(model);
                return View(model);
            }

            var evento = new Models.Entities.Evento
            {
                Nombre = model.Nombre,
                Descripcion = model.Descripcion,
                Fecha = model.Fecha,
                HoraInicio = model.HoraInicio,
                HoraFin = model.HoraFin,
                Lugar = model.Lugar,
                TipoEventoId = model.TipoEventoId,
                NivelId = model.NivelId,
                SeccionId = model.SeccionId,
                Obligatorio = model.Obligatorio,
                Activo = model.Activo,
                FechaCreacion = DateTime.Now
            };

            _context.Eventos.Add(evento);
            await _context.SaveChangesAsync();

            await _bitacoraService.RegistrarConsultaAsync(
                GetCurrentUserId(),
                $"Registro nuevo evento: {modelo.Nombre}",
                new { EventoId = evento.Id, Fecha = model.Fecha }
            );

            TempData["Success"] = "Evento creado exitosamente";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var evento = await _context.Eventos.FindAsync(id);
            if (evento == null)
                return NotFound();

            var model = new EventoViewModel
            {
                Id = evento.Id,
                Nombre = evento.Nombre,
                Descripcion = evento.Descripcion,
                Fecha = evento.Fecha,
                HoraInicio = evento.HoraInicio,
                HoraFin = evento.HoraFin,
                Lugar = evento.Lugar,
                TipoEventoId = evento.TipoEventoId,
                NivelId = evento.NivelId,
                SeccionId = evento.SeccionId,
                Obligatorio = evento.Obligatorio,
                Activo = evento.Activo
            };

            await LoadSelectLists(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EventoViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadSelectLists(model);
                return View(model);
            }

            var evento = await _context.Eventos.FindAsync(model.Id);
            if (evento == null)
                return NotFound();

            evento.Nombre = model.Nombre;
            evento.Descripcion = model.Descripcion;
            evento.Fecha = model.Fecha;
            evento.HoraInicio = model.HoraInicio;
            evento.HoraFin = model.HoraFin;
            evento.Lugar = model.Lugar;
            evento.TipoEventoId = model.TipoEventoId;
            evento.NivelId = model.NivelId;
            evento.SeccionId = model.SeccionId;
            evento.Obligatorio = model.Obligatorio;
            evento.Activo = model.Activo;

            await _context.SaveChangesAsync();

            await _bitacoraService.RegistrarConsultaAsync(
                GetCurrentUserId(),
                $"Actualización evento: {model.Nombre}",
                new { EventoId = model.Id }
            );

            TempData["Success"] = "Evento actualizado exitosamente";
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadSelectLists(EventoViewModel model)
        {
            model.TiposEventos = await _context.TiposEventos
                .Where(te => te.Activo)
                .Select(te => new SelectListItem { Value = te.Id.ToString(), Text = te.Nombre })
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
            model.TiposEventos.Insert(0, new SelectListItem { Value = "", Text = "-- Seleccione Tipo --" });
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
