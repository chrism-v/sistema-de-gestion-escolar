using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaGestionEscolar.Services;
using SistemaGestionEscolar.Models.ViewModels;

namespace SistemaGestionEscolar.Controllers
{
    [Authorize]
    public class PadresController : Controller
    {
        private readonly IPadreService _padreService;
        private readonly IBitacoraService _bitacoraService;

        public PadresController(IPadreService padreService, IBitacoraService bitacoraService)
        {
            _padreService = padreService;
            _bitacoraService = bitacoraService;
        }

        public async Task<IActionResult> Index()
        {
            var padres = await _padreService.GetAllPadresAsync();

            await _bitacoraService.RegistrarConsultaAsync(
                GetCurrentUserId(),
                "Consulta listado de padres de familia"
            );

            return View(padres);
        }

        public async Task<IActionResult> Details(int id)
        {
            var padre = await _padreService.GetPadreByIdAsync(id);
            if (padre == null)
                return NotFound();

            await _bitacoraService.RegistrarConsultaAsync(
                GetCurrentUserId(),
                $"Consulta detalles del padre: {padre.NombreCompleto}",
                new { PadreId = id }
            );

            return View(padre);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new PadreViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PadreViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (await _padreService.ExistsDuiAsync(model.Dui))
            {
                ModelState.AddModelError("Dui", "Ya existe un padre registrado con este DUI");
                return View(model);
            }

            var resultado = await _padreService.CreatePadreAsync(model);
            if (resultado)
            {
                await _bitacoraService.RegistrarConsultaAsync(
                    GetCurrentUserId(),
                    $"Registro nuevo padre: {model.NombreCompleto}",
                    new { Dui = model.Dui }
                );

                TempData["Success"] = "Padre registrado exitosamente";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Error al registrar el padre");
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var padre = await _padreService.GetPadreByIdAsync(id);
            if (padre == null)
                return NotFound();

            return View(padre);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(PadreViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (await _padreService.ExistsDuiAsync(model.Dui, model.Id))
            {
                ModelState.AddModelError("Dui", "Ya existe otro padre registrado con este DUI");
                return View(model);
            }

            var resultado = await _padreService.UpdatePadreAsync(model);
            if (resultado)
            {
                await _bitacoraService.RegistrarConsultaAsync(
                    GetCurrentUserId(),
                    $"Actualización datos del padre: {model.NombreCompleto}",
                    new { PadreId = model.Id, Dui = model.Dui }
                );

                TempData["Success"] = "Padre actualizado exitosamente";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Error al actualizar el padre");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            var padre = await _padreService.GetPadreByIdAsync(id);
            if (padre == null)
                return NotFound();

            var resultado = await _padreService.DeletePadreAsync(id);
            if (resultado)
            {
                await _bitacoraService.RegistrarConsultaAsync(
                    GetCurrentUserId(),
                    $"Eliminación lógica del padre: {padre.NombreCompleto}",
                    new { PadreId = id }
                );

                TempData["Success"] = "Padre desactivado exitosamente";
            }
            else
            {
                TempData["Error"] = "Error al desactivar el padre";
            }

            return RedirectToAction(nameof(Index));
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            return int.TryParse(userIdClaim, out int userId) ? userId : 0;
        }
    }
}
