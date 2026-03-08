using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyectocatering.AplicacionWeb.Models;
using Proyectocatering.DAL.DBCONTEXT;
using System;
using System.Linq;
using System.Globalization;
using System.Security.Claims;

namespace Proyectocatering.AplicacionWeb.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly CateringMgContext _context;

        public DashboardController(CateringMgContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var model = new DashboardViewModel();
            var fechaActual = DateTime.Now;
            var inicioMes = new DateTime(fechaActual.Year, fechaActual.Month, 1);
            var inicioAnio = new DateTime(fechaActual.Year, 1, 1);

            // Obtener información del usuario actual
            var rolUsuario = User.FindFirst(ClaimTypes.Role)?.Value;
            var permisos = User.FindFirst("Permisos")?.Value ?? "";

            ViewBag.RolUsuario = rolUsuario;
            ViewBag.Permisos = permisos;

            // Determinar qué datos puede ver según su rol
            var puedeVerFinanzas = rolUsuario == "Administrador" || rolUsuario == "Cajero";
            var puedeVerProduccion = rolUsuario == "Administrador" || rolUsuario == "Empleado";

            // ==================== DATOS FINANCIEROS ====================
            // Solo para Administrador y Cajero
            if (puedeVerFinanzas)
            {
                // Ingresos del mes actual
                model.IngresosMesActual = _context.Pagos
                    .Where(p => p.FechaPago.HasValue && p.FechaPago.Value >= inicioMes && p.Estado == "Completado")
                    .Sum(p => (decimal?)p.Monto) ?? 0;

                // Ingresos del año actual
                model.IngresosAnuales = _context.Pagos
                    .Where(p => p.FechaPago.HasValue && p.FechaPago.Value >= inicioAnio && p.Estado == "Completado")
                    .Sum(p => (decimal?)p.Monto) ?? 0;

                // Total pagos completados y pendientes
                model.TotalPagosCompletados = _context.Pagos
                    .Where(p => p.Estado == "Completado")
                    .Sum(p => (decimal?)p.Monto) ?? 0;

                model.TotalPagosPendientes = _context.Pagos
                    .Where(p => p.Estado == "Pendiente")
                    .Sum(p => (decimal?)p.Monto) ?? 0;

                // Ingresos por mes (últimos 12 meses)
                var fechaInicio12Meses = fechaActual.AddMonths(-11);
                var ingresosPorMes = _context.Pagos
                    .Where(p => p.FechaPago.HasValue && p.FechaPago.Value >= fechaInicio12Meses && p.Estado == "Completado")
                    .AsEnumerable()
                    .GroupBy(p => new {
                        Anio = p.FechaPago.Value.Year,
                        Mes = p.FechaPago.Value.Month
                    })
                    .Select(g => new
                    {
                        Anio = g.Key.Anio,
                        Mes = g.Key.Mes,
                        Total = g.Sum(p => p.Monto)
                    })
                    .OrderBy(x => x.Anio)
                    .ThenBy(x => x.Mes)
                    .ToList();

                // Llenar todos los meses
                var culture = new CultureInfo("es-ES");
                for (int i = 0; i < 12; i++)
                {
                    var fecha = fechaInicio12Meses.AddMonths(i);
                    var nombreMes = culture.DateTimeFormat.GetAbbreviatedMonthName(fecha.Month);

                    var ingreso = ingresosPorMes
                        .FirstOrDefault(x => x.Anio == fecha.Year && x.Mes == fecha.Month);

                    model.IngresosPorMes[nombreMes] = ingreso?.Total ?? 0m;
                }

                // Ingresos por tipo de pago
                try
                {
                    model.IngresosPorTipoPago = _context.Pagos
                        .Where(p => p.Estado == "Completado" && p.IdTipoPago != null)
                        .Include(p => p.IdTipoPagoNavigation)
                        .AsEnumerable()
                        .GroupBy(p => p.IdTipoPagoNavigation?.Nombre ?? "Sin especificar")
                        .Select(g => new
                        {
                            TipoPago = g.Key,
                            Total = g.Sum(p => p.Monto)
                        })
                        .ToDictionary(x => x.TipoPago, x => x.Total);
                }
                catch
                {
                    model.IngresosPorTipoPago = new Dictionary<string, decimal>
                    {
                        { "Efectivo", 0m },
                        { "Transferencia", 0m },
                        { "Tarjeta", 0m }
                    };
                }
            }

            // ==================== DATOS DE PEDIDOS ====================
            // Todos pueden ver pedidos
            model.PedidosMes = _context.Pedidos
                .Count(p => p.FechaEvento >= inicioMes);

            // Pedidos por estado
            model.PedidosPorEstado = _context.Pedidos
                .Where(p => p.FechaEvento >= inicioMes)
                .AsEnumerable()
                .GroupBy(p => p.Estado ?? "Sin estado")
                .Select(g => new
                {
                    Estado = g.Key,
                    Cantidad = g.Count()
                })
                .ToDictionary(x => x.Estado, x => x.Cantidad);

            if (!model.PedidosPorEstado.Any())
            {
                model.PedidosPorEstado = new Dictionary<string, int>
                {
                    { "Pendiente", 0 },
                    { "En Proceso", 0 },
                    { "Completado", 0 },
                    { "Cancelado", 0 }
                };
            }

            // ==================== DATOS DE INVENTARIO ====================
            // Solo para Administrador y Empleado
            if (puedeVerProduccion)
            {
                model.InsumosStockBajo = _context.Insumos
                    .Count(i => i.StockActual.HasValue && i.StockMinimo.HasValue &&
                               i.StockActual.Value < i.StockMinimo.Value);
            }

            return View(model);
        }
    }
}