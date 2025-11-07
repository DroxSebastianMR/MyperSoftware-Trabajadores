using Microsoft.AspNetCore.Mvc;
using MyperSoftware.Application.Interfaces;
using MyperSoftware.Data.Models;
using System.Threading.Tasks;

namespace MyperSoftware.Web.Controllers
{
    public class TrabajadoresController : Controller
    {
        private readonly ITrabajadorService _trabajadorService;

        public TrabajadoresController(ITrabajadorService trabajadorService)
        {
            _trabajadorService = trabajadorService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? sexo)
        {
            var lista = await _trabajadorService.ListarAsync();

            if (!string.IsNullOrEmpty(sexo))
                lista = lista.Where(t => t.Sexo.Equals(sexo, StringComparison.OrdinalIgnoreCase)).ToList();

            ViewBag.SexoSeleccionado = sexo;
            return View(lista);
        }
        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Trabajadores trabajador, IFormFile? FotoFile)
        {
            if (!ModelState.IsValid) return View(trabajador);

            if (FotoFile != null && FotoFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/fotos");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(FotoFile.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                    await FotoFile.CopyToAsync(stream);

                trabajador.Foto = "/uploads/fotos/" + fileName;
            }

            await _trabajadorService.RegistrarAsync(trabajador);
            TempData["mensaje"] = "Trabajador registrado exitosamente.";
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> EditModal(int id)
        {
            var lista = await _trabajadorService.ListarAsync();
            var trabajador = lista.FirstOrDefault(t => t.Id == id);
            if (trabajador == null)
                return NotFound();

            return PartialView("_EditModal", trabajador);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditModal(Trabajadores trabajador)
        {
            if (!ModelState.IsValid)
                return PartialView("_EditModal", trabajador);

            await _trabajadorService.ActualizarAsync(trabajador);
            return Json(new { success = true, message = "Trabajador actualizado correctamente." });
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var lista = await _trabajadorService.ListarAsync();
            var trabajador = lista.FirstOrDefault(t => t.Id == id);
            if (trabajador == null)
                return Json(new { success = false, message = "El trabajador no existe." });

            await _trabajadorService.EliminarAsync(trabajador);
            return Json(new { success = true, message = "Trabajador eliminado correctamente." });
        }
    }
}
