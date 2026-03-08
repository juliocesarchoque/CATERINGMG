using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyectocatering.DAL.DBCONTEXT;
using Proyectocatering.Entity;
using Proyectocatering.BLL.Interfaces;
using Proyectocatering.AplicacionWeb.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Proyectocatering.AplicacionWeb.Controllers
{
    [Authorize]
    public class PedidoController : Controller
    {
        private readonly CateringMgContext _context;
        private readonly IBitacoraService _bitacoraService;

        public PedidoController(CateringMgContext context, IBitacoraService bitacoraService)
        {
            _context = context;
            _bitacoraService = bitacoraService;
        }

        // Método auxiliar para obtener ID del usuario actual
        private int ObtenerIdUsuarioActual()
        {
            var idStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(idStr ?? "0");
        }

        // Método para llenar listas de dropdowns
        private async Task CargarListasAsync(PedidoViewModel model)
        {
            var clientes = await _context.Clientes.Where(c => c.Estado == true).ToListAsync();
            model.ListaClientes = clientes.Select(c => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = c.IdCliente.ToString(),
                Text = c.NombreCompleto
            }).ToList();

            var platos = await _context.Platos.Where(p => p.Activo == true).ToListAsync();
            model.ListaPlatos = platos.Select(p => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = p.IdPlato.ToString(),
                Text = p.Nombre
            }).ToList();

            model.PreciosPlatos = platos.ToDictionary(p => p.IdPlato, p => p.Precio);
        }

        // GET: Pedido/Index
        public async Task<IActionResult> Index()
        {
            try
            {
                var pedidos = await _context.Pedidos
                    .Include(p => p.IdClienteNavigation)
                    .Include(p => p.Pagos)
                    .Select(p => new PedidoViewModel
                    {
                        IdPedido = p.IdPedido,
                        IdCliente = p.IdCliente,
                        NombreCliente = p.IdClienteNavigation.NombreCompleto,
                        FechaEvento = p.FechaEvento,
                        Estado = p.Estado,
                        Observaciones = p.Observaciones,
                        UbicacionEvento = p.UbicacionEvento,
                        Total = p.Total,
                        TotalPagado = p.Pagos.Sum(pago => pago.Monto)
                    })
                    .ToListAsync();

                // ✅ IMPORTANTE: Retornar la vista Index.cshtml con la lista
                return View("Index", pedidos);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error en Index: {ex.Message}");
                Console.WriteLine($"Inner: {ex.InnerException?.Message}");
                TempData["Error"] = "Error al cargar los pedidos";
                return View("Index", new List<PedidoViewModel>());
            }
        }

        // GET: Pedido/Details/5
        [ActionName("Detalles")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pedido = await _context.Pedidos
                .Include(p => p.IdClienteNavigation)
                .Include(p => p.DetallePedidos)
                    .ThenInclude(d => d.Plato)
                .Include(p => p.Pagos)
                .FirstOrDefaultAsync(m => m.IdPedido == id);

            if (pedido == null)
            {
                return NotFound();
            }

            var viewModel = new PedidoViewModel
            {
                IdPedido = pedido.IdPedido,
                IdCliente = pedido.IdCliente,
                NombreCliente = pedido.IdClienteNavigation?.NombreCompleto ?? "Sin cliente",
                FechaEvento = pedido.FechaEvento,
                Estado = pedido.Estado ?? "Pendiente",
                Observaciones = pedido.Observaciones ?? "N/A",
                UbicacionEvento = pedido.UbicacionEvento ?? "Por definir",
                Total = pedido.Total,
                TotalPagado = pedido.Pagos?.Sum(pago => pago.Monto) ?? 0,
                Detalles = pedido.DetallePedidos?.Select(d => new DetallePedidoItem
                {
                    IdDetallePedido = d.IdDetallePedido,
                    IdPlato = d.IdPlato,
                    NombrePlato = d.Plato?.Nombre ?? "Sin nombre",
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario
                }).ToList() ?? new List<DetallePedidoItem>()
            };

            return View("Detalles", viewModel);
        }

        // GET: Pedido/Create
        public async Task<IActionResult> Create()
        {
            var model = new PedidoViewModel();
            await CargarListasAsync(model);
            return View("Create", model);
        }

        // GET: Pedido/Registrar (alias para Create)
        public async Task<IActionResult> Registrar()
        {
            var model = new PedidoViewModel();
            await CargarListasAsync(model);
            return View("Registrar", model);
        }

        // POST: Pedido/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PedidoViewModel model)
        {
            Console.WriteLine("\n========== INICIO CREATE ==========");
            Console.WriteLine($"IdCliente: {model.IdCliente}");
            Console.WriteLine($"Total: {model.Total}");
            Console.WriteLine($"FechaEvento: {model.FechaEvento}");
            Console.WriteLine($"Estado: {model.Estado}");
            Console.WriteLine($"UbicacionEvento: '{model.UbicacionEvento}'");
            Console.WriteLine($"Observaciones: '{model.Observaciones}'");
            Console.WriteLine($"Detalles count: {model.Detalles?.Count ?? 0}");

            // Asignar valores por defecto ANTES de validar ModelState
            if (string.IsNullOrWhiteSpace(model.UbicacionEvento))
                model.UbicacionEvento = "Por definir";

            if (string.IsNullOrWhiteSpace(model.Observaciones))
                model.Observaciones = "N/A";

            if (string.IsNullOrWhiteSpace(model.Estado))
                model.Estado = "Pendiente";

            // Validar que haya detalles ANTES de verificar ModelState
            if (model.Detalles == null || model.Detalles.Count == 0)
            {
                Console.WriteLine("❌ ERROR: Sin detalles en el pedido");
                ModelState.AddModelError("Detalles", "Debe agregar al menos un plato");
                await CargarListasAsync(model);
                return View("Create", model);
            }

            if (!ModelState.IsValid)
            {
                Console.WriteLine("\n❌ ModelState NO VÁLIDO:");
                foreach (var key in ModelState.Keys)
                {
                    var state = ModelState[key];
                    if (state.Errors.Count > 0)
                    {
                        Console.WriteLine($"  Campo: {key}");
                        foreach (var error in state.Errors)
                        {
                            Console.WriteLine($"    ERROR: {error.ErrorMessage}");
                            if (!string.IsNullOrEmpty(error.Exception?.Message))
                                Console.WriteLine($"    EXCEPCIÓN: {error.Exception.Message}");
                        }
                    }
                }

                await CargarListasAsync(model);
                return View("Create", model);
            }

            try
            {
                Console.WriteLine("\n✅ ModelState VÁLIDO, procediendo...");

                // Crear el pedido
                var pedido = new Pedido
                {
                    IdCliente = model.IdCliente,
                    FechaEvento = model.FechaEvento,
                    Estado = model.Estado,
                    Observaciones = model.Observaciones,
                    UbicacionEvento = model.UbicacionEvento,
                    Total = model.Total
                };

                _context.Add(pedido);
                await _context.SaveChangesAsync();

                Console.WriteLine($"✅ Pedido #{pedido.IdPedido} creado en BD");

                // Agregar detalles del pedido
                foreach (var detalle in model.Detalles)
                {
                    var detallePedido = new DetallePedido
                    {
                        IdPedido = pedido.IdPedido,
                        IdPlato = detalle.IdPlato,
                        Cantidad = detalle.Cantidad,
                        PrecioUnitario = detalle.PrecioUnitario
                    };
                    _context.Add(detallePedido);
                }
                await _context.SaveChangesAsync();
                Console.WriteLine($"✅ {model.Detalles.Count} detalles agregados");

                // Registrar en bitácora
                int idUsuario = ObtenerIdUsuarioActual();
                var cliente = await _context.Clientes.FindAsync(model.IdCliente);

                await _bitacoraService.RegistrarMovimiento(
                    idUsuario: idUsuario,
                    accion: $"Creó pedido #{pedido.IdPedido}",
                    modulo: "Pedidos",
                    detalle: $"Nuevo pedido para cliente {cliente?.NombreCompleto}. Estado: {pedido.Estado}. Ubicación: {pedido.UbicacionEvento}. Total: ${pedido.Total}",
                    tipoMovimiento: "Inserción",
                    direccionIp: HttpContext?.Connection?.RemoteIpAddress?.ToString() ?? ""
                );

                Console.WriteLine($"✅ Bitácora registrada");
                Console.WriteLine("========== FIN CREATE - ÉXITO ==========\n");

                TempData["Success"] = "Pedido registrado correctamente";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ EXCEPCIÓN EN CREATE:");
                Console.WriteLine($"Mensaje: {ex.Message}");
                Console.WriteLine($"Inner: {ex.InnerException?.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                Console.WriteLine("========== FIN CREATE - ERROR ==========\n");

                ModelState.AddModelError("", $"Error al crear pedido: {ex.Message}");
            }

            await CargarListasAsync(model);
            return View("Create", model);
        }

        // POST: Pedido/Registrar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(PedidoViewModel model)
        {
            return await Create(model);
        }

        // GET: Pedido/Edit/5
        [ActionName("Editar")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pedido = await _context.Pedidos
                .Include(p => p.DetallePedidos)
                    .ThenInclude(d => d.Plato)
                .Include(p => p.IdClienteNavigation)
                .FirstOrDefaultAsync(p => p.IdPedido == id);

            if (pedido == null)
            {
                return NotFound();
            }

            var model = new PedidoViewModel
            {
                IdPedido = pedido.IdPedido,
                IdCliente = pedido.IdCliente,
                NombreCliente = pedido.IdClienteNavigation?.NombreCompleto ?? "Cliente no disponible",
                FechaEvento = pedido.FechaEvento,
                Estado = pedido.Estado ?? "Pendiente",
                Observaciones = pedido.Observaciones ?? "N/A",
                UbicacionEvento = pedido.UbicacionEvento ?? "Por definir",
                Total = pedido.Total,
                Detalles = pedido.DetallePedidos?.Select(d => new DetallePedidoItem
                {
                    IdDetallePedido = d.IdDetallePedido,
                    IdPlato = d.IdPlato,
                    NombrePlato = d.Plato?.Nombre ?? "Sin nombre",
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario
                }).ToList() ?? new List<DetallePedidoItem>()
            };

            await CargarListasAsync(model);
            return View("Editar", model);
        }

        // POST: Pedido/Edit/5
        [HttpPost]
        [ActionName("Editar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PedidoViewModel model)
        {
            if (id != model.IdPedido)
            {
                return NotFound();
            }

            // Asignar valores por defecto ANTES de validar
            if (string.IsNullOrWhiteSpace(model.UbicacionEvento))
                model.UbicacionEvento = "Por definir";

            if (string.IsNullOrWhiteSpace(model.Observaciones))
                model.Observaciones = "Sin observaciones";

            if (string.IsNullOrWhiteSpace(model.Estado))
                model.Estado = "Pendiente";

            // ✅ Validar que el IdCliente no se haya modificado (seguridad adicional)
            var pedidoOriginal = await _context.Pedidos.AsNoTracking().FirstOrDefaultAsync(p => p.IdPedido == id);
            if (pedidoOriginal != null && pedidoOriginal.IdCliente != model.IdCliente)
            {
                ModelState.AddModelError("", "No se puede modificar el cliente de un pedido existente");
                var clienteNombre = await _context.Clientes.FindAsync(pedidoOriginal.IdCliente);
                model.NombreCliente = clienteNombre?.NombreCompleto ?? "Cliente no disponible";
                await CargarListasAsync(model);
                return View("Editar", model);
            }

            // Validar que haya detalles
            if (model.Detalles == null || model.Detalles.Count == 0)
            {
                ModelState.AddModelError("Detalles", "Debe agregar al menos un plato");
                var cliente = await _context.Clientes.FindAsync(model.IdCliente);
                model.NombreCliente = cliente?.NombreCompleto ?? "Cliente no disponible";
                await CargarListasAsync(model);
                return View("Editar", model);
            }

            if (!ModelState.IsValid)
            {
                Console.WriteLine("\n❌ ModelState NO VÁLIDO en Edit:");
                foreach (var key in ModelState.Keys)
                {
                    var state = ModelState[key];
                    if (state.Errors.Count > 0)
                    {
                        Console.WriteLine($"  Campo: {key}");
                        foreach (var error in state.Errors)
                        {
                            Console.WriteLine($"    ERROR: {error.ErrorMessage}");
                        }
                    }
                }
                var clienteError = await _context.Clientes.FindAsync(model.IdCliente);
                model.NombreCliente = clienteError?.NombreCompleto ?? "Cliente no disponible";
                await CargarListasAsync(model);
                return View("Editar", model);
            }

            try
            {
                // 1. CARGAR el pedido existente desde la BD
                var pedido = await _context.Pedidos.FindAsync(id);

                if (pedido == null)
                {
                    return NotFound();
                }

                // Guardar valores originales para la bitácora
                var estadoOriginal = pedido.Estado;
                var ubicacionOriginal = pedido.UbicacionEvento;
                var totalOriginal = pedido.Total;
                var observacionesOriginal = pedido.Observaciones;

                // 2. MODIFICAR las propiedades del pedido existente
                // ✅ NO modificar IdCliente
                pedido.FechaEvento = model.FechaEvento;
                pedido.Estado = model.Estado;
                pedido.Observaciones = model.Observaciones;
                pedido.UbicacionEvento = model.UbicacionEvento;
                pedido.Total = model.Total;

                // 3. Actualizar detalles: eliminar los antiguos
                var detallesActuales = await _context.DetallePedidos
                    .Where(d => d.IdPedido == id)
                    .ToListAsync();

                _context.DetallePedidos.RemoveRange(detallesActuales);

                // 4. Agregar los nuevos detalles
                foreach (var detalle in model.Detalles)
                {
                    var detallePedido = new DetallePedido
                    {
                        IdPedido = pedido.IdPedido,
                        IdPlato = detalle.IdPlato,
                        Cantidad = detalle.Cantidad,
                        PrecioUnitario = detalle.PrecioUnitario
                    };
                    _context.DetallePedidos.Add(detallePedido);
                }

                // 5. Guardar todos los cambios
                await _context.SaveChangesAsync();

                Console.WriteLine($"✅ Pedido #{id} actualizado correctamente");

                // 6. Registrar en bitácora
                int idUsuario = ObtenerIdUsuarioActual();
                var cliente = await _context.Clientes.FindAsync(pedido.IdCliente);

                string cambios = "";
                if (estadoOriginal != pedido.Estado)
                    cambios += $"Estado: {estadoOriginal} → {pedido.Estado}. ";
                if (ubicacionOriginal != pedido.UbicacionEvento)
                    cambios += $"Ubicación: {ubicacionOriginal} → {pedido.UbicacionEvento}. ";
                if (totalOriginal != pedido.Total)
                    cambios += $"Total: ${totalOriginal} → ${pedido.Total}. ";
                if (observacionesOriginal != pedido.Observaciones)
                    cambios += $"Observaciones modificadas. ";

                if (string.IsNullOrWhiteSpace(cambios))
                    cambios = "Detalles del pedido actualizados.";

                await _bitacoraService.RegistrarMovimiento(
                    idUsuario: idUsuario,
                    accion: $"Actualizó pedido #{pedido.IdPedido}",
                    modulo: "Pedidos",
                    detalle: $"Cliente: {cliente?.NombreCompleto}. Cambios: {cambios}",
                    tipoMovimiento: "Actualización",
                    direccionIp: HttpContext?.Connection?.RemoteIpAddress?.ToString() ?? ""
                );

                TempData["Success"] = "Pedido actualizado correctamente";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException dbEx)
            {
                Console.WriteLine($"❌ Error DB en Edit: {dbEx.InnerException?.Message}");
                ModelState.AddModelError("", $"Error de base de datos: {dbEx.InnerException?.Message ?? dbEx.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error en Edit: {ex.Message}");
                Console.WriteLine($"Inner: {ex.InnerException?.Message}");
                ModelState.AddModelError("", $"Error al actualizar pedido: {ex.Message}");
            }

            var clienteFinal = await _context.Clientes.FindAsync(model.IdCliente);
            model.NombreCliente = clienteFinal?.NombreCompleto ?? "Cliente no disponible";
            await CargarListasAsync(model);
            return View("Editar", model);
        }

        // GET: Pedido/Eliminar/5
        [HttpGet]
        [ActionName("Eliminar")]
        public async Task<IActionResult> Eliminar(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pedido = await _context.Pedidos
                .Include(p => p.IdClienteNavigation)
                .FirstOrDefaultAsync(m => m.IdPedido == id);

            if (pedido == null)
            {
                return NotFound();
            }

            var viewModel = new PedidoViewModel
            {
                IdPedido = pedido.IdPedido,
                IdCliente = pedido.IdCliente,
                NombreCliente = pedido.IdClienteNavigation?.NombreCompleto ?? "Sin cliente",
                FechaEvento = pedido.FechaEvento,
                Estado = pedido.Estado ?? "Pendiente",
                Observaciones = pedido.Observaciones ?? "N/A",
                UbicacionEvento = pedido.UbicacionEvento ?? "Por definir",
                Total = pedido.Total
            };

            return View("Eliminar", viewModel);
        }

        // POST: Pedido/Eliminar/5
        [HttpPost]
        [ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            try
            {
                var pedido = await _context.Pedidos
                    .Include(p => p.DetallePedidos)
                        .ThenInclude(d => d.OrdenProduccions)
                    .Include(p => p.Pagos)
                    .FirstOrDefaultAsync(p => p.IdPedido == id);

                if (pedido == null)
                {
                    TempData["Error"] = "No se encontró el pedido";
                    return RedirectToAction(nameof(Index));
                }

                // Guardar información para la bitácora
                var cliente = await _context.Clientes.FindAsync(pedido.IdCliente);
                string infoCliente = cliente?.NombreCompleto ?? "Sin cliente";
                string estadoAnterior = pedido.Estado;
                string ubicacion = pedido.UbicacionEvento ?? "N/A";
                decimal total = pedido.Total;

                // 1. Eliminar órdenes de producción relacionadas a los detalles
                foreach (var detalle in pedido.DetallePedidos)
                {
                    if (detalle.OrdenProduccions != null && detalle.OrdenProduccions.Any())
                    {
                        _context.RemoveRange(detalle.OrdenProduccions);
                    }
                }

                // 2. Eliminar detalles del pedido
                if (pedido.DetallePedidos != null && pedido.DetallePedidos.Any())
                {
                    _context.DetallePedidos.RemoveRange(pedido.DetallePedidos);
                }

                // 3. Eliminar pagos relacionados
                if (pedido.Pagos != null && pedido.Pagos.Any())
                {
                    _context.Pagos.RemoveRange(pedido.Pagos);
                }

                // 4. Finalmente eliminar el pedido
                _context.Pedidos.Remove(pedido);

                // Guardar todos los cambios
                await _context.SaveChangesAsync();

                // Registrar en bitácora
                int idUsuario = ObtenerIdUsuarioActual();

                await _bitacoraService.RegistrarMovimiento(
                    idUsuario: idUsuario,
                    accion: $"Eliminó pedido #{id}",
                    modulo: "Pedidos",
                    detalle: $"Cliente: {infoCliente}. Estado anterior: {estadoAnterior}. Ubicación: {ubicacion}. Total: ${total}. Se eliminaron también {pedido.DetallePedidos?.Count ?? 0} detalles y {pedido.Pagos?.Count ?? 0} pagos.",
                    tipoMovimiento: "Eliminación",
                    direccionIp: HttpContext?.Connection?.RemoteIpAddress?.ToString() ?? ""
                );

                TempData["Success"] = "Pedido eliminado correctamente";
            }
            catch (DbUpdateException dbEx)
            {
                TempData["Error"] = $"Error de base de datos al eliminar: {dbEx.InnerException?.Message ?? dbEx.Message}";
                Console.WriteLine($"Error DB: {dbEx.InnerException?.Message}");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al eliminar pedido: {ex.Message}";
                Console.WriteLine($"Error general: {ex.Message}");
                Console.WriteLine($"Inner: {ex.InnerException?.Message}");
                Console.WriteLine($"Stack: {ex.StackTrace}");
            }

            return RedirectToAction(nameof(Index));
        }

        private bool PedidoExists(int id)
        {
            return _context.Pedidos.Any(e => e.IdPedido == id);
        }

        // MÉTODO AJAX para autocompletado de clientes
        [HttpGet]
        public async Task<JsonResult> BuscarClientes(string termino)
        {
            if (string.IsNullOrWhiteSpace(termino))
            {
                return Json(new List<object>());
            }

            var clientes = await _context.Clientes
                .Where(c => c.Estado == true &&
                           (c.NombreCompleto.Contains(termino) ||
                            c.Telefono.Contains(termino) ||
                            c.Correo.Contains(termino)))
                .Select(c => new
                {
                    id = c.IdCliente,
                    nombre = c.NombreCompleto
                })
                .Take(10)
                .ToListAsync();

            return Json(clientes);
        }
    }
}