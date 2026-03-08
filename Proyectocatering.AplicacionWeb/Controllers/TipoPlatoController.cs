using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyectocatering.AplicacionWeb.Models;
using Proyectocatering.DAL.DBCONTEXT;
using Proyectocatering.Entity;
using System.Threading.Tasks;
using System;

namespace Proyectocatering.AplicacionWeb.Controllers
{
    public class TipoPlatoController : Controller
    {
        private readonly CateringMgContext _context;

        public TipoPlatoController(CateringMgContext context)
        {
            _context = context;
        }

        // GET: Listar todos los tipos de platos
        public async Task<IActionResult> Index()
        {
            var tiposPlatos = await _context.TipoPlatos
                .Include(t => t.Platos) // Incluir los platos asociados
                .ToListAsync();
            return View(tiposPlatos);
        }

        // GET: Mostrar formulario de registro
        [HttpGet]
        public IActionResult Registrar()
        {
            return View();
        }

        // POST: Guardar nuevo tipo de plato
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(TipoPlatoViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                // Validar que no exista un tipo de plato con el mismo nombre
                var existe = await _context.TipoPlatos
                    .AnyAsync(t => t.Nombre.ToLower() == model.Nombre.ToLower());

                if (existe)
                {
                    ModelState.AddModelError("Nombre", "Ya existe un tipo de plato con ese nombre");
                    return View(model);
                }

                var tipoPlato = new TipoPlato
                {
                    Nombre = model.Nombre.Trim()
                };

                _context.TipoPlatos.Add(tipoPlato);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Tipo de plato registrado correctamente";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al registrar tipo de plato: {ex.Message}");
                ModelState.AddModelError("", "Ocurrió un error al registrar el tipo de plato");
                return View(model);
            }
        }

        // GET: Mostrar formulario de edición
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var tipoPlato = await _context.TipoPlatos.FindAsync(id);
            if (tipoPlato == null)
                return NotFound();

            var model = new TipoPlatoViewModel
            {
                IdTipoPlato = tipoPlato.IdTipoPlato,
                Nombre = tipoPlato.Nombre
            };

            return View(model);
        }

        // POST: Actualizar tipo de plato
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int idTipoPlato, TipoPlatoViewModel model)
        {
            try
            {
                // Asignar el ID al modelo si viene vacío
                if (model.IdTipoPlato == 0)
                    model.IdTipoPlato = idTipoPlato;

                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                var tipoPlato = await _context.TipoPlatos.FindAsync(model.IdTipoPlato);
                if (tipoPlato == null)
                    return NotFound();

                // Validar que el nuevo nombre no exista en otro registro
                var existe = await _context.TipoPlatos
                    .AnyAsync(t => t.Nombre.ToLower() == model.Nombre.ToLower()
                        && t.IdTipoPlato != model.IdTipoPlato);

                if (existe)
                {
                    ModelState.AddModelError("Nombre", "Ya existe otro tipo de plato con ese nombre");
                    return View(model);
                }

                tipoPlato.Nombre = model.Nombre.Trim();
                _context.Update(tipoPlato);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Tipo de plato actualizado correctamente";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar tipo de plato: {ex.Message}");
                ModelState.AddModelError("", "Ocurrió un error al actualizar el tipo de plato");
                return View(model);
            }
        }

        // GET: Eliminar tipo de plato (con confirmación)
        [HttpGet]
        public async Task<IActionResult> Eliminar(int id)
        {
            var tipoPlato = await _context.TipoPlatos
                .Include(t => t.Platos)
                .FirstOrDefaultAsync(t => t.IdTipoPlato == id);

            if (tipoPlato == null)
                return NotFound();

            // Verificar si hay platos asociados
            if (tipoPlato.Platos.Count > 0)
            {
                TempData["Error"] = $"No se puede eliminar este tipo de plato porque tiene {tipoPlato.Platos.Count} plato(s) asociado(s)";
                return RedirectToAction(nameof(Index));
            }

            _context.TipoPlatos.Remove(tipoPlato);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Tipo de plato eliminado correctamente";
            return RedirectToAction(nameof(Index));
        }
    }
}