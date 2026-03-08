using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyectocatering.AplicacionWeb.Models;
using Proyectocatering.DAL.DBCONTEXT;
using Proyectocatering.Entity;
using Proyectocatering.BLL.Interfaces;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.IO;
using System;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using System.Linq;

namespace Proyectocatering.AplicacionWeb.Controllers
{
    [Authorize]
    public class PlatoController : Controller
    {
        private readonly CateringMgContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IBitacoraService _bitacoraService;

        public PlatoController(CateringMgContext context, IWebHostEnvironment webHostEnvironment, IBitacoraService bitacoraService)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
            _bitacoraService = bitacoraService;
        }

        // Método auxiliar para obtener ID del usuario actual
        private int ObtenerIdUsuarioActual()
        {
            var idStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(idStr ?? "0");
        }

        public async Task<IActionResult> Index()
        {
            var platos = await _context.Platos
                .Include(p => p.IdTipoPlatoNavigation)
                .Select(p => new PlatoViewModel
                {
                    IdPlato = p.IdPlato,
                    Nombre = p.Nombre,
                    Descripcion = p.Descripcion,
                    Precio = p.Precio,
                    Activo = p.Activo ?? false,
                    IdTipoPlato = p.IdTipoPlato ?? 0,
                    NombreTipoPlato = p.IdTipoPlatoNavigation != null ? p.IdTipoPlatoNavigation.Nombre : "Sin tipo",
                    ImagenUrl = string.IsNullOrEmpty(p.ImagenUrl) ? "/img/placeholder.png" : p.ImagenUrl
                })
                .ToListAsync();

            return View(platos);
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var plato = await _context.Platos.FindAsync(id);
            if (plato == null) return NotFound();

            var model = new PlatoViewModel
            {
                IdPlato = plato.IdPlato,
                Nombre = plato.Nombre,
                Descripcion = plato.Descripcion,
                Precio = plato.Precio,
                Activo = plato.Activo ?? false,
                IdTipoPlato = plato.IdTipoPlato ?? 0,
                ImagenUrl = plato.ImagenUrl
            };

            ViewBag.TipoPlatos = await GetTipoPlatosSelectList();
            return View("_EditarPlatoParcial", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(PlatoViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.TipoPlatos = await GetTipoPlatosSelectList();
                return View("_EditarPlatoParcial", model);
            }

            try
            {
                var platoOriginal = await _context.Platos.AsNoTracking().FirstOrDefaultAsync(p => p.IdPlato == model.IdPlato);
                var plato = await _context.Platos.FindAsync(model.IdPlato);
                if (plato == null) return NotFound();

                // Actualizar propiedades
                plato.Nombre = model.Nombre;
                plato.Descripcion = model.Descripcion;
                plato.Precio = model.Precio;
                plato.Activo = model.Activo;
                plato.IdTipoPlato = model.IdTipoPlato;

                // Manejo de imagen
                if (model.Imagen != null && model.Imagen.Length > 0)
                {
                    // Eliminar imagen anterior si existe
                    if (!string.IsNullOrEmpty(plato.ImagenUrl))
                    {
                        var oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath,
                            plato.ImagenUrl.TrimStart('/'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    // Guardar nueva imagen
                    plato.ImagenUrl = await ProcessUploadedFile(model.Imagen);
                }

                _context.Update(plato);
                await _context.SaveChangesAsync();

                // Registrar en bitácora
                int idUsuario = ObtenerIdUsuarioActual();
                var tipoPlato = await _context.TipoPlatos.FindAsync(model.IdTipoPlato);

                string cambios = "";
                if (platoOriginal?.Nombre != plato.Nombre)
                    cambios += $"Nombre: {platoOriginal?.Nombre} → {plato.Nombre}. ";
                if (platoOriginal?.Precio != plato.Precio)
                    cambios += $"Precio: ${platoOriginal?.Precio} → ${plato.Precio}. ";
                if (platoOriginal?.Activo != plato.Activo)
                    cambios += $"Estado: {(platoOriginal?.Activo == true ? "Activo" : "Inactivo")} → {(plato.Activo == true ? "Activo" : "Inactivo")}. ";
                if (platoOriginal?.Descripcion != plato.Descripcion)
                    cambios += $"Descripción modificada. ";

                await _bitacoraService.RegistrarMovimiento(
                    idUsuario: idUsuario,
                    accion: $"Actualizó plato: {plato.Nombre}",
                    modulo: "Configuración",
                    detalle: $"Plato: {plato.Nombre}. Tipo: {tipoPlato?.Nombre}. Cambios: {cambios}",
                    tipoMovimiento: "Actualización"
                );

                TempData["Success"] = "Plato actualizado correctamente";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar plato: {ex.Message}");
                TempData["Error"] = "Ocurrió un error al actualizar el plato";
                ViewBag.TipoPlatos = await GetTipoPlatosSelectList();
                return View("_EditarPlatoParcial", model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                var plato = await _context.Platos.FindAsync(id);
                if (plato == null) return NotFound();

                if (!string.IsNullOrEmpty(plato.ImagenUrl))
                {
                    var imagePath = Path.Combine(_webHostEnvironment.WebRootPath, plato.ImagenUrl.TrimStart('/'));
                    if (System.IO.File.Exists(imagePath))
                        System.IO.File.Delete(imagePath);
                }

                _context.Platos.Remove(plato);
                await _context.SaveChangesAsync();

                // Registrar en bitácora
                int idUsuario = ObtenerIdUsuarioActual();

                await _bitacoraService.RegistrarMovimiento(
                    idUsuario: idUsuario,
                    accion: $"Eliminó plato: {plato.Nombre}",
                    modulo: "Configuración",
                    detalle: $"Plato eliminado. Nombre: {plato.Nombre}. Precio: ${plato.Precio}",
                    tipoMovimiento: "Eliminación"
                );

                TempData["Success"] = "Plato eliminado correctamente";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar plato: {ex.Message}");
                TempData["Error"] = "Ocurrió un error al eliminar el plato";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Registrar()
        {
            ViewBag.TipoPlatos = await GetTipoPlatosSelectList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(PlatoViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ViewBag.TipoPlatos = await GetTipoPlatosSelectList();
                    return View(model);
                }

                if (!await _context.TipoPlatos.AnyAsync(t => t.IdTipoPlato == model.IdTipoPlato))
                {
                    ModelState.AddModelError("IdTipoPlato", "Tipo de plato no válido");
                    ViewBag.TipoPlatos = await GetTipoPlatosSelectList();
                    return View(model);
                }

                var plato = new Plato
                {
                    Nombre = model.Nombre,
                    Descripcion = model.Descripcion,
                    Precio = model.Precio,
                    Activo = true,
                    IdTipoPlato = model.IdTipoPlato,
                    ImagenUrl = await ProcessUploadedFile(model.Imagen)
                };

                _context.Platos.Add(plato);
                await _context.SaveChangesAsync();

                // Registrar en bitácora
                int idUsuario = ObtenerIdUsuarioActual();
                var tipoPlato = await _context.TipoPlatos.FindAsync(model.IdTipoPlato);

                await _bitacoraService.RegistrarMovimiento(
                    idUsuario: idUsuario,
                    accion: $"Creó plato: {plato.Nombre}",
                    modulo: "Configuración",
                    detalle: $"Nuevo plato. Nombre: {plato.Nombre}. Precio: ${plato.Precio}. Tipo: {tipoPlato?.Nombre}",
                    tipoMovimiento: "Inserción"
                );

                TempData["Success"] = "Plato registrado correctamente";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al registrar plato: {ex.Message}");
                ModelState.AddModelError("", "Ocurrió un error al registrar el plato");
                ViewBag.TipoPlatos = await GetTipoPlatosSelectList();
                return View(model);
            }
        }

        private async Task<SelectList> GetTipoPlatosSelectList()
        {
            var tipos = await _context.TipoPlatos.ToListAsync();
            return new SelectList(tipos, "IdTipoPlato", "Nombre");
        }

        private async Task<string> ProcessUploadedFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return "/img/placeholder.png";

            try
            {
                var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "img", "platos");

                // Crear carpeta si no existe
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }

                return $"/img/platos/{uniqueFileName}";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar imagen: {ex.Message}");
                return "/img/placeholder.png";
            }
        }
    }
}