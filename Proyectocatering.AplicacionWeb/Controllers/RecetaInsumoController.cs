using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proyectocatering.AplicacionWeb.Models;
using Proyectocatering.DAL.DBCONTEXT;
using Proyectocatering.Entity;
using System.Linq;

namespace Proyectocatering.AplicacionWeb.Controllers
{
    public class RecetaInsumoController : Controller
    {
        private readonly CateringMgContext _context;

        public RecetaInsumoController(CateringMgContext context)
        {
            _context = context;
        }

        // GET: RecetaInsumo
        // Lista todas las recetas para elegir
        public IActionResult Index()
        {
            var recetas = _context.Receta
                .Include(r => r.IdPlatoNavigation)
                .ToList();

            return View(recetas);
        }

        // GET: RecetaInsumo/Detalles/5
        // Muestra el detalle de insumos y formulario para receta específica
        public IActionResult Detalles(int id)
        {
            var receta = _context.Receta
                .Include(r => r.IdPlatoNavigation)
                .FirstOrDefault(r => r.IdReceta == id);

            if (receta == null)
                return NotFound();

            var model = new RecetaInsumoViewModel
            {
                IdReceta = receta.IdReceta,
                NombreReceta = receta.IdPlatoNavigation.Nombre,
                ListaInsumos = _context.Insumos
                    .Where(i => i.Activo == true)
                    .Select(i => new SelectListItem
                    {
                        Value = i.IdInsumo.ToString(),
                        Text = i.Nombre + " (" + i.UnidadMedida + ")"
                    }).ToList(),
                InsumosAsignados = _context.RecetaInsumos
                    .Where(ri => ri.IdReceta == id)
                    .Include(ri => ri.IdInsumoNavigation)
                    .Select(ri => new InsumoAsignadoDto
                    {
                        IdRecetaInsumo = ri.IdRecetaInsumo,
                        IdInsumo = ri.IdInsumo,
                        NombreInsumo = ri.IdInsumoNavigation.Nombre,
                        UnidadMedida = ri.IdInsumoNavigation.UnidadMedida,
                        Cantidad = ri.Cantidad
                    }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Agregar(RecetaInsumoViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Verificar si el insumo ya existe en la receta
                    var existe = _context.RecetaInsumos
                        .Any(ri => ri.IdReceta == model.IdReceta && ri.IdInsumo == model.IdInsumo);

                    if (existe)
                    {
                        TempData["Error"] = "Este insumo ya está agregado a la receta. Use el botón 'Editar' para modificar la cantidad.";
                        return RedirectToAction(nameof(Detalles), new { id = model.IdReceta });
                    }

                    // Obtener el insumo para verificar su unidad de medida
                    var insumo = _context.Insumos.FirstOrDefault(i => i.IdInsumo == model.IdInsumo);

                    if (insumo == null)
                    {
                        TempData["Error"] = "Insumo no encontrado.";
                        return RedirectToAction(nameof(Detalles), new { id = model.IdReceta });
                    }

                    // Convertir de gramos a kilogramos si la unidad del insumo es kg
                    decimal cantidadFinal = model.Cantidad;
                    bool esKilogramo = insumo.UnidadMedida.ToLower().Contains("kg") ||
                                      insumo.UnidadMedida.ToLower().Contains("kilo");

                    if (esKilogramo)
                    {
                        // El usuario ingresó en gramos, convertir a kg
                        cantidadFinal = model.Cantidad / 1000;
                    }

                    var recetaInsumo = new RecetaInsumo
                    {
                        IdReceta = model.IdReceta,
                        IdInsumo = model.IdInsumo,
                        Cantidad = cantidadFinal
                    };

                    _context.RecetaInsumos.Add(recetaInsumo);
                    _context.SaveChanges();

                    if (esKilogramo)
                    {
                        TempData["Mensaje"] = $"Insumo agregado correctamente. {model.Cantidad}g = {cantidadFinal:0.####}kg";
                    }
                    else
                    {
                        TempData["Mensaje"] = "Insumo agregado correctamente.";
                    }

                    return RedirectToAction(nameof(Detalles), new { id = model.IdReceta });
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "Error al guardar: " + ex.Message;
                }
            }
            else
            {
                var errores = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                TempData["Error"] = "<ul>" + string.Join("", errores.Select(e => $"<li>{e}</li>")) + "</ul>";
            }

            // Recargar datos para la vista si hay error
            model.ListaInsumos = _context.Insumos
                .Where(i => i.Activo == true)
                .Select(i => new SelectListItem
                {
                    Value = i.IdInsumo.ToString(),
                    Text = i.Nombre + " (" + i.UnidadMedida + ")"
                }).ToList();

            model.NombreReceta = _context.Receta
                .Where(r => r.IdReceta == model.IdReceta)
                .Select(r => r.IdPlatoNavigation.Nombre)
                .FirstOrDefault();

            model.InsumosAsignados = _context.RecetaInsumos
                .Where(ri => ri.IdReceta == model.IdReceta)
                .Include(ri => ri.IdInsumoNavigation)
                .Select(ri => new InsumoAsignadoDto
                {
                    IdRecetaInsumo = ri.IdRecetaInsumo,
                    IdInsumo = ri.IdInsumo,
                    NombreInsumo = ri.IdInsumoNavigation.Nombre,
                    UnidadMedida = ri.IdInsumoNavigation.UnidadMedida,
                    Cantidad = ri.Cantidad
                }).ToList();

            return View("Detalles", model);
        }

        // ========== NUEVO: EDITAR INSUMO ==========

        /// <summary>
        /// Obtener datos del insumo para edición (AJAX)
        /// </summary>
        [HttpGet]
        public IActionResult ObtenerInsumo(int idRecetaInsumo)
        {
            var recetaInsumo = _context.RecetaInsumos
                .Include(ri => ri.IdInsumoNavigation)
                .FirstOrDefault(ri => ri.IdRecetaInsumo == idRecetaInsumo);

            if (recetaInsumo == null)
                return Json(new { success = false, message = "Insumo no encontrado" });

            return Json(new
            {
                success = true,
                data = new
                {
                    idRecetaInsumo = recetaInsumo.IdRecetaInsumo,
                    idInsumo = recetaInsumo.IdInsumo,
                    nombreInsumo = recetaInsumo.IdInsumoNavigation.Nombre,
                    unidadMedida = recetaInsumo.IdInsumoNavigation.UnidadMedida,
                    cantidad = recetaInsumo.Cantidad
                }
            });
        }

        /// <summary>
        /// Actualizar la cantidad de un insumo en la receta
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(int idRecetaInsumo, decimal cantidad, int idReceta)
        {
            try
            {
                if (cantidad <= 0)
                {
                    TempData["Error"] = "La cantidad debe ser mayor a cero.";
                    return RedirectToAction(nameof(Detalles), new { id = idReceta });
                }

                var recetaInsumo = _context.RecetaInsumos.Find(idRecetaInsumo);

                if (recetaInsumo == null)
                {
                    TempData["Error"] = "No se encontró el insumo a editar.";
                    return RedirectToAction(nameof(Detalles), new { id = idReceta });
                }

                // Actualizar la cantidad
                recetaInsumo.Cantidad = cantidad;
                _context.SaveChanges();

                TempData["Mensaje"] = "Cantidad actualizada correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al actualizar: " + ex.Message;
            }

            return RedirectToAction(nameof(Detalles), new { id = idReceta });
        }

        [HttpPost]
        public IActionResult Eliminar(int idRecetaInsumo, int idReceta)
        {
            var recetaInsumo = _context.RecetaInsumos.Find(idRecetaInsumo);
            if (recetaInsumo != null)
            {
                _context.RecetaInsumos.Remove(recetaInsumo);
                _context.SaveChanges();
                TempData["Mensaje"] = "Insumo eliminado correctamente.";
            }
            else
            {
                TempData["Error"] = "No se encontró el insumo a eliminar.";
            }

            return RedirectToAction(nameof(Detalles), new { id = idReceta });
        }
    }
}