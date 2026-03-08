using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proyectocatering.AplicacionWeb.Models;
using Proyectocatering.DAL.DBCONTEXT;
using Proyectocatering.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proyectocatering.AplicacionWeb.Controllers
{
    public class PagoController : Controller
    {
        private readonly CateringMgContext _context;

        public PagoController(CateringMgContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var pagos = await _context.Pagos
                .Include(p => p.IdPedidoNavigation)
                    .ThenInclude(ped => ped.IdClienteNavigation)
                .Include(p => p.IdPedidoNavigation)
                    .ThenInclude(ped => ped.DetallePedidos)
                .Include(p => p.IdTipoPagoNavigation)
                .Select(p => new PagoViewModel
                {

                    IdPago = p.IdPago,
                    IdPedido = p.IdPedido,
                    NombreCliente = p.IdPedidoNavigation.IdClienteNavigation.NombreCompleto,
                    Monto = p.Monto,
                    FechaPago = p.FechaPago ?? DateTime.Today,
                    IdTipoPago = p.IdTipoPago ?? 0,
                    NombreTipoPago = p.IdTipoPagoNavigation != null ? p.IdTipoPagoNavigation.Nombre : "",
                    Estado = p.Estado,
                    TotalPedido = p.IdPedidoNavigation.Total

                })
                .ToListAsync();

            return View(pagos);
        }


        public async Task<IActionResult> Registrar()
        {
            var model = new PagoViewModel
            {
                FechaPago = DateTime.Today,
                ListaPedidos = await ObtenerListaPedidos(),
                ListaTipoPago = await ObtenerListaTipoPago()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(PagoViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.ListaPedidos = await ObtenerListaPedidos();
                model.ListaTipoPago = await ObtenerListaTipoPago();
                return View(model);
            }

            try
            {
                var nuevoPago = new Pago
                {
                    IdPedido = model.IdPedido,
                    Monto = model.Monto,
                    // Aquí no uso ?? porque en el ViewModel FechaPago es DateTime no nullable
                    FechaPago = model.FechaPago,
                    // Igual con IdTipoPago
                    IdTipoPago = model.IdTipoPago,
                    Estado = model.Estado
                };

                _context.Pagos.Add(nuevoPago);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Ocurrió un error al guardar el pago: " + ex.Message);
                model.ListaPedidos = await ObtenerListaPedidos();
                model.ListaTipoPago = await ObtenerListaTipoPago();
                return View(model);
            }
        }

        public async Task<IActionResult> Editar(int id)
        {
            var pago = await _context.Pagos.FindAsync(id);
            if (pago == null)
            {
                return NotFound();
            }

            var pedido = await _context.Pedidos
                .Include(p => p.IdClienteNavigation)
                .FirstOrDefaultAsync(p => p.IdPedido == pago.IdPedido);

            var tipoPago = await _context.TipoPagos
                .FirstOrDefaultAsync(tp => tp.IdTipoPago == pago.IdTipoPago);

            var model = new PagoViewModel
            {
                IdPago = pago.IdPago,
                IdPedido = pago.IdPedido,
                Monto = pago.Monto,
                FechaPago = pago.FechaPago ?? DateTime.Today,
                IdTipoPago = pago.IdTipoPago ?? 0,
                Estado = pago.Estado,
                NombreCliente = pedido?.IdClienteNavigation?.NombreCompleto ?? "",
                ListaPedidos = await ObtenerListaPedidos(),
                ListaTipoPago = await ObtenerListaTipoPago()
            };

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(PagoViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.ListaPedidos = await ObtenerListaPedidos();
                model.ListaTipoPago = await ObtenerListaTipoPago();
                return View(model);
            }

            try
            {
                var pago = await _context.Pagos.FindAsync(model.IdPago);
                if (pago == null) return NotFound();

                pago.IdPedido = model.IdPedido;
                pago.Monto = model.Monto;
                // Aquí no uso ?? por lo mismo explicado arriba
                pago.FechaPago = model.FechaPago;
                pago.IdTipoPago = model.IdTipoPago;
                pago.Estado = model.Estado;

                _context.Pagos.Update(pago);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Ocurrió un error al editar el pago: " + ex.Message);
                model.ListaPedidos = await ObtenerListaPedidos();
                model.ListaTipoPago = await ObtenerListaTipoPago();
                return View(model);
            }

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var pago = await _context.Pagos.FindAsync(id);
            if (pago == null)
            {
                return NotFound();
            }

            try
            {
                _context.Pagos.Remove(pago);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // Aquí puedes redirigir con un mensaje de error si quieres
                ModelState.AddModelError("", "Ocurrió un error al eliminar el pago: " + ex.Message);
                return RedirectToAction(nameof(Index));
            }
        }


        // MÉTODOS PRIVADOS AUXILIARES
        private async Task<List<SelectListItem>> ObtenerListaPedidos()
        {
            return await _context.Pedidos
                .Include(p => p.IdClienteNavigation)
                .Select(p => new SelectListItem
                {
                    Value = p.IdPedido.ToString(),
                    Text = "Pedido #" + p.IdPedido + " - " + p.IdClienteNavigation.NombreCompleto
                })
                .ToListAsync();
        }

        private async Task<List<SelectListItem>> ObtenerListaTipoPago()
        {
            return await _context.TipoPagos
                .Select(tp => new SelectListItem
                {
                    Value = tp.IdTipoPago.ToString(),
                    Text = tp.Nombre
                })
                .ToListAsync();
        }
    }
}
