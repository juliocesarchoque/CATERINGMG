using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proyectocatering.AplicacionWeb.Models;
using Proyectocatering.DAL.DBCONTEXT;
using Proyectocatering.Entity;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Proyectocatering.AplicacionWeb.Controllers
{
    public class OrdenProduccionController : Controller
    {
        private readonly CateringMgContext _context;

        public OrdenProduccionController(CateringMgContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            try
            {
                Console.WriteLine("========== INICIO Index() ==========");

                var ordenes = _context.OrdenProduccions
                    .AsNoTracking()
                    .Include(o => o.DetallePedido)
                        .ThenInclude(dp => dp.Pedido)
                            .ThenInclude(p => p.IdClienteNavigation)
                    .Include(o => o.DetallePedido)
                        .ThenInclude(dp => dp.Plato)
                    .OrderByDescending(o => o.IdOrdenProduccion)
                    .ToList();

                Console.WriteLine($"✅ Total de órdenes cargadas: {ordenes.Count}");

                if (ordenes.Count == 0)
                {
                    Console.WriteLine("⚠️ No hay registros en la tabla OrdenProduccion");
                    TempData["Info"] = "No hay órdenes de producción registradas. Haz clic en 'Nueva Orden' para crear una.";
                    return View(new List<OrdenProduccionListarViewModel>());
                }

                var modelo = new List<OrdenProduccionListarViewModel>();

                foreach (var orden in ordenes)
                {
                    try
                    {
                        Console.WriteLine($"\n--- Procesando Orden ID: {orden.IdOrdenProduccion} ---");

                        if (orden.DetallePedido == null)
                        {
                            Console.WriteLine($"❌ Orden {orden.IdOrdenProduccion}: DetallePedido es NULL");
                            continue;
                        }

                        if (orden.DetallePedido.Pedido == null)
                        {
                            Console.WriteLine($"❌ Orden {orden.IdOrdenProduccion}: Pedido es NULL");
                            continue;
                        }

                        string nombreCliente = "Sin cliente";
                        if (orden.DetallePedido.Pedido.IdClienteNavigation != null)
                        {
                            nombreCliente = orden.DetallePedido.Pedido.IdClienteNavigation.NombreCompleto ?? "Sin nombre";
                        }

                        string nombrePlato = "Sin plato";
                        if (orden.DetallePedido.Plato != null)
                        {
                            nombrePlato = orden.DetallePedido.Plato.Nombre ?? "Sin nombre";
                        }

                        var item = new OrdenProduccionListarViewModel
                        {
                            IdOrdenProduccion = orden.IdOrdenProduccion,
                            NumeroPedido = orden.DetallePedido.Pedido.IdPedido,
                            NombreCliente = nombreCliente,
                            Platos = new List<string> { nombrePlato },
                            Cantidades = new List<int> { orden.DetallePedido.Cantidad },
                            FechaInicio = orden.FechaInicio,
                            FechaFin = orden.FechaFin,
                            Estado = string.IsNullOrWhiteSpace(orden.Estado) ? "Pendiente" : orden.Estado.Trim(),
                            Prioridad = string.IsNullOrWhiteSpace(orden.Prioridad) ? "Normal" : orden.Prioridad.Trim()
                        };

                        modelo.Add(item);
                    }
                    catch (Exception exItem)
                    {
                        Console.WriteLine($"❌ Error procesando orden {orden.IdOrdenProduccion}: {exItem.Message}");
                    }
                }

                Console.WriteLine($"\n========== RESUMEN ==========");
                Console.WriteLine($"Órdenes en el modelo final: {modelo.Count}");
                Console.WriteLine("================================\n");

                return View(modelo);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ ERROR CRÍTICO en Index(): {ex.Message}");
                TempData["Error"] = $"Error al cargar las órdenes: {ex.Message}";
                return View(new List<OrdenProduccionListarViewModel>());
            }
        }

        [HttpGet]
        public IActionResult Registrar()
        {
            var vm = new OrdenProduccionViewModel
            {
                Observaciones = "Sin observaciones",
                ListaPedidos = ObtenerPedidos(),
                ListaEmpleados = ObtenerEmpleados(),
                FechaInicio = DateTime.Now,
                FechaFin = DateTime.Now.AddDays(1),
                Estado = "Pendiente",
                Prioridad = "Normal"
            };
            return View(vm);
        }

        [HttpGet]
        public IActionResult GetDetalles(int pedidoId)
        {
            var pedido = _context.Pedidos
                .Include(p => p.DetallePedidos)
                    .ThenInclude(d => d.Plato)
                .FirstOrDefault(p => p.IdPedido == pedidoId);

            if (pedido == null)
                return Json(new { success = false });

            var detalles = pedido.DetallePedidos.Select(d => new
            {
                d.IdDetallePedido,
                d.IdPlato,
                PlatoNombre = d.Plato?.Nombre ?? "Sin nombre",
                d.Cantidad
            }).ToList();

            return Json(new
            {
                success = true,
                fechaEvento = pedido.FechaEvento.ToString("yyyy-MM-dd"),
                detalles
            });
        }

        [HttpGet]
        public IActionResult BuscarPedidos(string term)
        {
            if (string.IsNullOrEmpty(term))
                return Json(new List<object>());

            var pedidos = _context.Pedidos
                .Include(p => p.IdClienteNavigation)
                .Where(p => p.IdPedido.ToString().Contains(term)
                         || (p.IdClienteNavigation != null && p.IdClienteNavigation.NombreCompleto.Contains(term)))
                .Select(p => new
                {
                    idPedido = p.IdPedido,
                    texto = $"#{p.IdPedido} - {(p.IdClienteNavigation != null ? p.IdClienteNavigation.NombreCompleto : "Sin cliente")} - {p.FechaEvento:dd/MM/yyyy}"
                })
                .Take(10)
                .ToList();

            return Json(pedidos);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Registrar(OrdenProduccionViewModel vm)
        {
            if (vm.IdPedido <= 0)
            {
                ModelState.AddModelError("", "Debe seleccionar un pedido válido.");
                vm.ListaPedidos = ObtenerPedidos();
                vm.ListaEmpleados = ObtenerEmpleados();
                return View(vm);
            }

            var seleccionados = vm.Detalles?.Where(d => d.Selected).ToList();
            if (seleccionados == null || !seleccionados.Any())
            {
                ModelState.AddModelError("", "Seleccione al menos un plato del pedido.");
                vm.ListaPedidos = ObtenerPedidos();
                vm.ListaEmpleados = ObtenerEmpleados();
                return View(vm);
            }

            try
            {
                var primerDetalle = _context.DetallePedidos
                    .Include(dp => dp.Pedido)
                    .FirstOrDefault(dp => dp.IdDetallePedido == seleccionados.First().IdDetallePedido);

                if (primerDetalle == null)
                {
                    ModelState.AddModelError("", "No se encontró el pedido asociado.");
                    vm.ListaPedidos = ObtenerPedidos();
                    vm.ListaEmpleados = ObtenerEmpleados();
                    return View(vm);
                }

                DateTime fechaFin = primerDetalle.Pedido.FechaEvento;
                DateTime fechaInicio = fechaFin.AddDays(-7);

                DateTime finalFechaInicio = vm.FechaInicio != default(DateTime) && vm.FechaInicio.Year > 1900
                    ? vm.FechaInicio
                    : fechaInicio;

                DateTime finalFechaFin = vm.FechaFin.HasValue && vm.FechaFin.Value.Year > 1900
                    ? vm.FechaFin.Value
                    : fechaFin;

                string estadoDefecto = string.IsNullOrWhiteSpace(vm.Estado) ? "Pendiente" : vm.Estado.Trim();
                string prioridadDefecto = string.IsNullOrWhiteSpace(vm.Prioridad) ? "Normal" : vm.Prioridad.Trim();

                foreach (var det in seleccionados)
                {
                    var orden = new OrdenProduccion
                    {
                        IdDetallePedido = det.IdDetallePedido,
                        FechaInicio = finalFechaInicio,
                        FechaFin = finalFechaFin,
                        Estado = estadoDefecto,
                        Prioridad = prioridadDefecto,
                        Observaciones = string.IsNullOrWhiteSpace(vm.Observaciones) ? null : vm.Observaciones.Trim()
                    };

                    _context.OrdenProduccions.Add(orden);
                }

                _context.SaveChanges();
                TempData["Success"] = "Orden de producción registrada correctamente";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al registrar orden: {ex.Message}");
                ModelState.AddModelError("", "Error al guardar: " + ex.Message);
                vm.ListaPedidos = ObtenerPedidos();
                vm.ListaEmpleados = ObtenerEmpleados();
                return View(vm);
            }
        }

        [HttpGet]
        public IActionResult Detalles(int id)
        {
            var orden = _context.OrdenProduccions
                .Include(o => o.DetallePedido)
                    .ThenInclude(dp => dp.Pedido)
                        .ThenInclude(p => p.IdClienteNavigation)
                .Include(o => o.DetallePedido)
                    .ThenInclude(dp => dp.Plato)
                .FirstOrDefault(o => o.IdOrdenProduccion == id);

            if (orden == null)
                return NotFound();

            // ✅ CAMBIO PRINCIPAL: Usar MovimientoInsumo en lugar de ConsumoInsumo
            var consumos = _context.MovimientoInsumos
                .Where(m => m.IdOrdenProduccion == id && m.TipoMovimiento == "Salida")
                .Include(m => m.IdInsumoNavigation)
                .Select(m => new ConsumoRegistradoDto
                {
                    NombreInsumo = m.IdInsumoNavigation.Nombre,
                    CantidadConsumida = m.Cantidad,
                    UnidadMedida = m.IdInsumoNavigation.UnidadMedida,
                    FechaConsumo = m.FechaMovimiento,
                    StockRestante = m.IdInsumoNavigation.StockActual ?? 0,
                    StockMinimo = m.IdInsumoNavigation.StockMinimo ?? 0
                })
                .OrderByDescending(c => c.FechaConsumo)
                .ToList();

            var model = new OrdenProduccionDetalleViewModel
            {
                IdOrdenProduccion = orden.IdOrdenProduccion,
                NumeroPedido = orden.DetallePedido.Pedido.IdPedido,
                NombreCliente = orden.DetallePedido.Pedido.IdClienteNavigation?.NombreCompleto ?? "Sin cliente",
                PlatoNombre = orden.DetallePedido.Plato?.Nombre ?? "Sin plato",
                Cantidad = orden.DetallePedido.Cantidad,
                FechaInicio = orden.FechaInicio ?? DateTime.Now,
                FechaFin = orden.FechaFin ?? DateTime.Now,
                Estado = orden.Estado ?? "Pendiente",
                Prioridad = orden.Prioridad ?? "Normal",
                Observaciones = orden.Observaciones,
                ConsumosRegistrados = consumos
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult Editar(int id)
        {
            var orden = _context.OrdenProduccions
                .Include(o => o.DetallePedido)
                    .ThenInclude(dp => dp.Pedido)
                        .ThenInclude(p => p.IdClienteNavigation)
                .Include(o => o.DetallePedido)
                    .ThenInclude(dp => dp.Plato)
                .FirstOrDefault(o => o.IdOrdenProduccion == id);

            if (orden == null)
                return NotFound();

            var model = new OrdenProduccionEditarViewModel
            {
                IdOrdenProduccion = orden.IdOrdenProduccion,
                NumeroPedido = orden.DetallePedido.Pedido.IdPedido,
                NombreCliente = orden.DetallePedido.Pedido.IdClienteNavigation?.NombreCompleto ?? "Sin cliente",
                PlatoNombre = orden.DetallePedido.Plato?.Nombre ?? "Sin plato",
                Cantidad = orden.DetallePedido.Cantidad,
                FechaInicio = orden.FechaInicio ?? DateTime.Now,
                FechaFin = orden.FechaFin ?? DateTime.Now,
                Estado = orden.Estado ?? "Pendiente",
                Prioridad = orden.Prioridad ?? "Normal",
                Observaciones = orden.Observaciones
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(int id, OrdenProduccionEditarViewModel model)
        {
            if (id != model.IdOrdenProduccion)
                return NotFound();

            if (model.FechaInicio == default || model.FechaInicio.Year < 1900)
                ModelState.AddModelError("FechaInicio", "La fecha de inicio no es válida");

            if (model.FechaFin == default || model.FechaFin.Year < 1900)
                ModelState.AddModelError("FechaFin", "La fecha de fin no es válida");

            if (model.FechaInicio > model.FechaFin)
                ModelState.AddModelError("FechaFin", "La fecha de fin debe ser mayor o igual a la fecha de inicio");

            if (string.IsNullOrWhiteSpace(model.Estado))
                model.Estado = "Pendiente";

            if (string.IsNullOrWhiteSpace(model.Prioridad))
                model.Prioridad = "Normal";

            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var orden = _context.OrdenProduccions.FirstOrDefault(o => o.IdOrdenProduccion == id);

                if (orden == null)
                    return NotFound();

                orden.FechaInicio = model.FechaInicio;
                orden.FechaFin = model.FechaFin;
                orden.Estado = model.Estado.Trim();
                orden.Prioridad = model.Prioridad.Trim();
                orden.Observaciones = string.IsNullOrWhiteSpace(model.Observaciones) ? null : model.Observaciones.Trim();

                _context.SaveChanges();

                TempData["Success"] = "Orden de producción actualizada correctamente";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al actualizar: {ex.Message}");
                return View(model);
            }
        }

        [HttpGet]
        public IActionResult Eliminar(int id)
        {
            try
            {
                var orden = _context.OrdenProduccions.FirstOrDefault(o => o.IdOrdenProduccion == id);
                if (orden == null)
                    return NotFound();

                _context.OrdenProduccions.Remove(orden);
                _context.SaveChanges();

                TempData["Success"] = "Orden de producción eliminada correctamente";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al eliminar: " + ex.Message;
            }

            return RedirectToAction("Index");
        }

        // ==================== REGISTRAR CONSUMO ====================

        [HttpGet]
        public IActionResult RegistrarConsumo(int id)
        {
            var orden = _context.OrdenProduccions
                .Include(o => o.DetallePedido)
                    .ThenInclude(dp => dp.Plato)
                        .ThenInclude(p => p.Receta)
                            .ThenInclude(r => r.RecetaInsumos)
                                .ThenInclude(ri => ri.IdInsumoNavigation)
                .Include(o => o.DetallePedido)
                    .ThenInclude(dp => dp.Pedido)
                .FirstOrDefault(o => o.IdOrdenProduccion == id);

            if (orden == null)
                return NotFound();

            // ✅ CAMBIO: Usar MovimientoInsumo
            var consumosExistentes = _context.MovimientoInsumos
                .Where(m => m.IdOrdenProduccion == id && m.TipoMovimiento == "Salida")
                .Include(m => m.IdInsumoNavigation)
                .ToList();

            var model = new ConsumoInsumoViewModel
            {
                IdOrdenProduccion = orden.IdOrdenProduccion,
                NumeroPedido = orden.DetallePedido.Pedido.IdPedido,
                PlatoNombre = orden.DetallePedido.Plato?.Nombre ?? "Sin plato",
                CantidadPedido = orden.DetallePedido.Cantidad,
                Estado = orden.Estado ?? "Pendiente",
                InsumosReceta = new List<InsumoRecetaItem>(),
                ConsumosRegistrados = consumosExistentes.Select(m => new ConsumoRegistradoItem
                {
                    IdConsumo = m.IdMovimiento,
                    NombreInsumo = m.IdInsumoNavigation.Nombre,
                    CantidadConsumida = m.Cantidad,
                    UnidadMedida = m.IdInsumoNavigation.UnidadMedida,
                    FechaConsumo = m.FechaMovimiento
                }).ToList()
            };

            // Cargar insumos de la receta
            if (orden.DetallePedido.Plato?.Receta != null)
            {
                var receta = orden.DetallePedido.Plato.Receta.FirstOrDefault();
                if (receta != null && receta.RecetaInsumos != null)
                {
                    foreach (var ri in receta.RecetaInsumos)
                    {
                        if (ri.IdInsumoNavigation != null)
                        {
                            decimal cantidadNecesaria = ri.Cantidad * orden.DetallePedido.Cantidad;

                            model.InsumosReceta.Add(new InsumoRecetaItem
                            {
                                IdInsumo = ri.IdInsumo,
                                NombreInsumo = ri.IdInsumoNavigation.Nombre,
                                CantidadPorPlato = ri.Cantidad,
                                CantidadNecesaria = cantidadNecesaria,
                                UnidadMedida = ri.IdInsumoNavigation.UnidadMedida,
                                StockActual = ri.IdInsumoNavigation.StockActual ?? 0,
                                CantidadAConsumir = cantidadNecesaria
                            });
                        }
                    }
                }
            }

            // Si no hay receta, cargar insumos disponibles
            if (!model.InsumosReceta.Any())
            {
                model.InsumosDisponibles = _context.Insumos
                    .Where(i => i.Activo == true)
                    .Select(i => new SelectListItem
                    {
                        Value = i.IdInsumo.ToString(),
                        Text = $"{i.Nombre} - Stock: {i.StockActual} {i.UnidadMedida}"
                    })
                    .ToList();
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RegistrarConsumo(ConsumoInsumoViewModel model)
        {
            if (model.IdOrdenProduccion <= 0)
            {
                TempData["Error"] = "Orden de producción inválida";
                return RedirectToAction("Index");
            }

            try
            {
                var consumosValidos = model.InsumosReceta?
                    .Where(i => i.CantidadAConsumir > 0)
                    .ToList();

                if (consumosValidos == null || !consumosValidos.Any())
                {
                    TempData["Warning"] = "Debe especificar al menos un insumo a consumir";
                    return RedirectToAction("RegistrarConsumo", new { id = model.IdOrdenProduccion });
                }

                using (var transaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        foreach (var item in consumosValidos)
                        {
                            var insumo = _context.Insumos.FirstOrDefault(i => i.IdInsumo == item.IdInsumo);

                            if (insumo == null)
                                throw new Exception($"Insumo {item.NombreInsumo} no encontrado");

                            if (insumo.StockActual < item.CantidadAConsumir)
                                throw new Exception($"Stock insuficiente de {insumo.Nombre}. Disponible: {insumo.StockActual}, Requerido: {item.CantidadAConsumir}");

                            // ✅ CAMBIO PRINCIPAL: Registrar en MovimientoInsumo como "Salida"
                            var movimiento = new MovimientoInsumo
                            {
                                FechaMovimiento = DateTime.Now,
                                TipoMovimiento = "Salida",
                                Descripcion = $"Consumo en Orden de Producción #{model.IdOrdenProduccion} - {item.NombreInsumo}",
                                IdEmpleado = ObtenerIdEmpleadoActual(),
                                IdInsumo = item.IdInsumo,
                                Cantidad = item.CantidadAConsumir,
                                IdOrdenProduccion = model.IdOrdenProduccion
                            };
                            _context.MovimientoInsumos.Add(movimiento);

                            // Actualizar stock
                            insumo.StockActual -= item.CantidadAConsumir;

                            Console.WriteLine($"✅ Consumo registrado: {insumo.Nombre} - {item.CantidadAConsumir} {insumo.UnidadMedida}");
                        }

                        // Actualizar estado de la orden
                        var orden = _context.OrdenProduccions.FirstOrDefault(o => o.IdOrdenProduccion == model.IdOrdenProduccion);
                        if (orden != null && orden.Estado == "Pendiente")
                        {
                            orden.Estado = "En Progreso";
                            orden.FechaInicio = DateTime.Now;
                        }

                        _context.SaveChanges();
                        transaction.Commit();

                        TempData["Success"] = "Consumo de insumos registrado correctamente";
                        return RedirectToAction("Detalles", new { id = model.IdOrdenProduccion });
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al registrar consumo: {ex.Message}");
                TempData["Error"] = $"Error al registrar consumo: {ex.Message}";
                return RedirectToAction("RegistrarConsumo", new { id = model.IdOrdenProduccion });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RegistrarConsumoManual(int idOrdenProduccion, int idInsumo, decimal cantidad)
        {
            try
            {
                var insumo = _context.Insumos.FirstOrDefault(i => i.IdInsumo == idInsumo);

                if (insumo == null)
                    return Json(new { success = false, message = "Insumo no encontrado" });

                if (insumo.StockActual < cantidad)
                    return Json(new { success = false, message = $"Stock insuficiente. Disponible: {insumo.StockActual}" });

                using (var transaction = _context.Database.BeginTransaction())
                {
                    // ✅ CAMBIO: Registrar en MovimientoInsumo
                    var movimiento = new MovimientoInsumo
                    {
                        FechaMovimiento = DateTime.Now,
                        TipoMovimiento = "Salida",
                        Descripcion = $"Consumo manual - Orden #{idOrdenProduccion}",
                        IdEmpleado = ObtenerIdEmpleadoActual(),
                        IdInsumo = idInsumo,
                        Cantidad = cantidad,
                        IdOrdenProduccion = idOrdenProduccion
                    };
                    _context.MovimientoInsumos.Add(movimiento);

                    // Actualizar stock
                    insumo.StockActual -= cantidad;

                    _context.SaveChanges();
                    transaction.Commit();
                }

                return Json(new { success = true, message = "Consumo registrado correctamente" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
                return Json(new { success = false, message = ex.Message });
            }
        }

        // ========== MÉTODOS AUXILIARES ==========

        private List<SelectListItem> ObtenerPedidos()
        {
            return _context.Pedidos
                .Select(p => new SelectListItem
                {
                    Value = p.IdPedido.ToString(),
                    Text = $"Pedido #{p.IdPedido}"
                }).ToList();
        }

        private List<SelectListItem> ObtenerEmpleados()
        {
            return _context.Empleados
                .Select(e => new SelectListItem
                {
                    Value = e.IdEmpleado.ToString(),
                    Text = e.NombreCompleto ?? "Sin nombre"
                }).ToList();
        }

        private int ObtenerIdEmpleadoActual()
        {
            // TODO: Implementar según tu sistema de autenticación
            // Ejemplo con Claims:
            // var idEmpleadoClaim = User.FindFirst("IdEmpleado")?.Value;
            // return int.TryParse(idEmpleadoClaim, out int id) ? id : 1;

            return 1; // ID por defecto - CAMBIAR ESTO
        }
    }
}