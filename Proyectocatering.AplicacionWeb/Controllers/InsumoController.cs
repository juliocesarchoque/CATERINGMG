using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proyectocatering.AplicacionWeb.Models;
using Proyectocatering.DAL.DBCONTEXT;
using Proyectocatering.Entity;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Authorization;

namespace Proyectocatering.AplicacionWeb.Controllers
{
    [Authorize(Roles = "Administrador,Empleado")] // ⬅️ AGREGAR ESTA LÍNEA

    public class InsumoController : Controller
    {
        private readonly CateringMgContext _context;

        public InsumoController(CateringMgContext context)
        {
            _context = context;
        }

        private List<SelectListItem> ObtenerUnidades()
        {
            return new List<SelectListItem>
            {
                new("Kilogramos (kg)", "kg"),
                new("Gramos (g)", "g"),
                new("Litros (l)", "l"),
                new("Mililitros (ml)", "ml"),
                new("Unidades (u)", "u"),
                new("Paquetes (pqt)", "pqt")
            };
        }

        // GET: Insumo
        public async Task<IActionResult> Index()
        {
            var insumos = await _context.Insumos.ToListAsync();
            var model = insumos.Select(i => new InsumoViewModel
            {
                IdInsumo = i.IdInsumo,
                Nombre = i.Nombre,
                Descripcion = i.Descripcion,
                UnidadMedida = i.UnidadMedida,
                StockMinimo = i.StockMinimo,
                StockActual = i.StockActual,
                Activo = i.Activo ?? false
            }).ToList();
            return View(model);
        }

        // GET: Insumo/Detalles/5
        public async Task<IActionResult> Detalles(int id)
        {
            var insumo = await _context.Insumos.FindAsync(id);
            if (insumo == null) return NotFound();

            var model = new InsumoViewModel
            {
                IdInsumo = insumo.IdInsumo,
                Nombre = insumo.Nombre,
                Descripcion = insumo.Descripcion,
                UnidadMedida = insumo.UnidadMedida,
                StockMinimo = insumo.StockMinimo,
                StockActual = insumo.StockActual,
                Activo = insumo.Activo ?? false
            };
            return View(model);
        }

        // GET: Insumo/Crear
        public IActionResult Crear()
        {
            var model = new InsumoViewModel
            {
                Activo = true,
                UnidadesMedida = ObtenerUnidades()
            };
            return View(model);
        }

        // POST: Insumo/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(InsumoViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.UnidadesMedida = ObtenerUnidades();
                return View(model);
            }

            var insumo = new Insumo
            {
                Nombre = model.Nombre,
                Descripcion = model.Descripcion,
                UnidadMedida = model.UnidadMedida,
                StockMinimo = model.StockMinimo,
                StockActual = model.StockActual,
                Activo = model.Activo
            };

            _context.Insumos.Add(insumo);
            await _context.SaveChangesAsync();

            // Registrar movimiento inicial si hay stock
            if (model.StockActual > 0)
            {
                // Obtener empleado logueado desde claims
                int empleadoId = 1; // Default temporal
                var claimEmpleado = User.FindFirst("EmpleadoId")?.Value;
                if (!string.IsNullOrEmpty(claimEmpleado) && int.TryParse(claimEmpleado, out int parsedId))
                    empleadoId = parsedId;

                var movimiento = new MovimientoInsumo
                {
                    FechaMovimiento = DateTime.Now,
                    TipoMovimiento = "Ingreso",
                    Descripcion = "Registro inicial de stock para nuevo insumo",
                    IdEmpleado = empleadoId,
                    IdInsumo = insumo.IdInsumo,
                    Cantidad = model.StockActual ?? 0,
                    PrecioUnitario = 0
                };
                _context.MovimientoInsumos.Add(movimiento);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Insumo/Editar/5
        public async Task<IActionResult> Editar(int id)
        {
            var insumo = await _context.Insumos.FindAsync(id);
            if (insumo == null) return NotFound();

            var model = new InsumoViewModel
            {
                IdInsumo = insumo.IdInsumo,
                Nombre = insumo.Nombre,
                Descripcion = insumo.Descripcion,
                UnidadMedida = insumo.UnidadMedida,
                StockMinimo = insumo.StockMinimo,
                StockActual = insumo.StockActual,
                Activo = insumo.Activo ?? false,
                UnidadesMedida = ObtenerUnidades()
            };
            return View(model);
        }

        // POST: Insumo/Editar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, InsumoViewModel model)
        {
            if (id != model.IdInsumo) return BadRequest();

            if (!ModelState.IsValid)
            {
                model.UnidadesMedida = ObtenerUnidades();
                return View(model);
            }

            var insumo = await _context.Insumos.FindAsync(id);
            if (insumo == null) return NotFound();

            insumo.Nombre = model.Nombre;
            insumo.Descripcion = model.Descripcion;
            insumo.UnidadMedida = model.UnidadMedida;
            insumo.StockMinimo = model.StockMinimo;
            insumo.StockActual = model.StockActual;
            insumo.Activo = model.Activo;

            _context.Update(insumo);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // POST: Insumo/Eliminar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var insumo = await _context.Insumos.FindAsync(id);
            if (insumo == null) return NotFound();

            _context.Insumos.Remove(insumo);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Insumo/RegistrarMovimiento/5
        public async Task<IActionResult> RegistrarMovimiento(int id)
        {
            var insumo = await _context.Insumos.FindAsync(id);
            if (insumo == null) return NotFound();

            var model = new MovimientoInsumoViewModel
            {
                IdInsumo = insumo.IdInsumo,
                InsumoNombre = insumo.Nombre,
                TiposMovimiento = new List<SelectListItem>
                {
                    new SelectListItem { Value = "Ingreso", Text = "Ingreso" },
                    new SelectListItem { Value = "Salida", Text = "Salida" }
                },
                Insumos = await _context.Insumos
                    .Select(i => new SelectListItem { Value = i.IdInsumo.ToString(), Text = i.Nombre })
                    .ToListAsync(),
                Empleados = await _context.Empleados
                    .Select(e => new SelectListItem { Value = e.IdEmpleado.ToString(), Text = e.NombreCompleto })
                    .ToListAsync()
            };

            return View(model);
        }

        // POST: Insumo/RegistrarMovimiento
        // POST: Insumo/RegistrarMovimiento
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistrarMovimiento(MovimientoInsumoViewModel model)
        {
            // ✅ PRIMERO: Obtener el insumo y poblar InsumoNombre
            var insumo = await _context.Insumos.FindAsync(model.IdInsumo);
            if (insumo == null)
            {
                ModelState.AddModelError("", "El insumo seleccionado no existe.");
                await RepoblarDropdowns(model);
                return View(model);
            }

            // ✅ Poblar InsumoNombre y remover del ModelState
            model.InsumoNombre = insumo.Nombre;
            ModelState.Remove("InsumoNombre");

            // Inicializar empleadoId
            int empleadoId = 0;

            var empleadoIdClaim = User.FindFirst("EmpleadoId")?.Value;
            if (string.IsNullOrEmpty(empleadoIdClaim) || !int.TryParse(empleadoIdClaim, out empleadoId))
            {
                ModelState.AddModelError("", "No se pudo identificar al empleado logueado.");
                await RepoblarDropdowns(model);
                return View(model);
            }

            var empleadoLogueado = await _context.Empleados.FindAsync(empleadoId);
            if (empleadoLogueado == null)
            {
                ModelState.AddModelError("", "El empleado logueado no existe en la base de datos.");
                await RepoblarDropdowns(model);
                return View(model);
            }

            // Validaciones
            if (string.IsNullOrEmpty(model.TipoMovimiento) || (model.TipoMovimiento != "Ingreso" && model.TipoMovimiento != "Salida"))
                ModelState.AddModelError("TipoMovimiento", "Debe seleccionar un tipo de movimiento válido.");

            if (model.Cantidad <= 0)
                ModelState.AddModelError("Cantidad", "La cantidad debe ser mayor a cero.");

            if (model.TipoMovimiento == "Ingreso" && (!model.PrecioUnitario.HasValue || model.PrecioUnitario <= 0))
                ModelState.AddModelError("PrecioUnitario", "Debe ingresar un precio unitario válido mayor a cero para el ingreso.");

            if (model.TipoMovimiento == "Salida" && (insumo.StockActual ?? 0) < model.Cantidad)
                ModelState.AddModelError("Cantidad", $"No hay suficiente stock. Stock actual: {insumo.StockActual}");

            if (!ModelState.IsValid)
            {
                await RepoblarDropdowns(model);
                return View(model);
            }

            var movimiento = new MovimientoInsumo
            {
                FechaMovimiento = DateTime.Now,
                TipoMovimiento = model.TipoMovimiento,
                Descripcion = model.Descripcion,
                IdEmpleado = empleadoLogueado.IdEmpleado,
                IdInsumo = model.IdInsumo,
                Cantidad = model.Cantidad,
                PrecioUnitario = model.TipoMovimiento == "Ingreso" ? model.PrecioUnitario : null
            };

            if (model.TipoMovimiento == "Ingreso")
                insumo.StockActual = (insumo.StockActual ?? 0) + model.Cantidad;
            else
                insumo.StockActual = (insumo.StockActual ?? 0) - model.Cantidad;

            _context.MovimientoInsumos.Add(movimiento);
            _context.Update(insumo);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Método privado para repoblar dropdowns
        private async Task RepoblarDropdowns(MovimientoInsumoViewModel model)
        {
            model.TiposMovimiento = new List<SelectListItem>
            {
                new SelectListItem { Value = "Ingreso", Text = "Ingreso" },
                new SelectListItem { Value = "Salida", Text = "Salida" }
            };

            model.Insumos = await _context.Insumos
                .Select(i => new SelectListItem { Value = i.IdInsumo.ToString(), Text = i.Nombre })
                .ToListAsync();

            model.Empleados = await _context.Empleados
                .Select(e => new SelectListItem { Value = e.IdEmpleado.ToString(), Text = e.NombreCompleto })
                .ToListAsync();
        }
    }
}
