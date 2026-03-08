using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyectocatering.AplicacionWeb.Models;
using Proyectocatering.DAL.DBCONTEXT;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Proyectocatering.AplicacionWeb.Controllers
{
    [Authorize]
    public class ReportePedidosController : Controller
    {
        private readonly CateringMgContext _context;

        public ReportePedidosController(CateringMgContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(DateTime? fechaDesde, DateTime? fechaHasta, string estado, int? idCliente)
        {
            var model = new ReportePedidosViewModel
            {
                FechaDesde = fechaDesde ?? DateTime.Now.AddMonths(-1),
                FechaHasta = fechaHasta ?? DateTime.Now,
                Estado = estado,
                IdCliente = idCliente
            };

            var query = _context.Pedidos
                .Include(p => p.IdClienteNavigation)
                .Include(p => p.DetallePedidos)
                    .ThenInclude(d => d.Plato) // ✅ Incluir platos
                .AsQueryable();

            // Filtros
            if (model.FechaDesde.HasValue)
                query = query.Where(p => p.FechaEvento >= model.FechaDesde.Value);

            if (model.FechaHasta.HasValue)
                query = query.Where(p => p.FechaEvento <= model.FechaHasta.Value);

            if (!string.IsNullOrEmpty(estado))
                query = query.Where(p => p.Estado == estado);

            if (idCliente.HasValue)
                query = query.Where(p => p.IdCliente == idCliente.Value);

            var pedidos = await query.OrderByDescending(p => p.IdPedido).ToListAsync();

            // Mapear a items del reporte
            model.Pedidos = pedidos.Select(p => new PedidoReporteItem
            {
                IdPedido = p.IdPedido,
                Cliente = p.IdClienteNavigation?.NombreCompleto ?? "N/A",
                FechaEvento = p.FechaEvento,
                Estado = p.Estado,
                UbicacionEvento = p.UbicacionEvento ?? "N/A",
                Total = p.Total,
                CantidadPlatos = p.DetallePedidos?.Sum(d => d.Cantidad) ?? 0
            }).ToList();

            // Estadísticas básicas
            model.TotalPedidos = model.Pedidos.Count;
            model.TotalVentas = model.Pedidos.Sum(p => p.Total);
            model.PromedioVenta = model.TotalPedidos > 0 ? (model.TotalVentas / model.TotalPedidos) : 0m;

            model.PedidosPorEstado = model.Pedidos
                .GroupBy(p => p.Estado)
                .ToDictionary(g => g.Key, g => g.Count());

            // ✅ NUEVO: Calcular platos más vendidos
            var platosMasVendidos = pedidos
                .SelectMany(p => p.DetallePedidos)
                .Where(d => d.Plato != null)
                .GroupBy(d => new { d.IdPlato, d.Plato.Nombre })
                .Select(g => new PlatoVendidoItem
                {
                    IdPlato = g.Key.IdPlato,
                    NombrePlato = g.Key.Nombre ?? "Sin nombre",
                    CantidadVendida = g.Sum(d => d.Cantidad),
                    TotalVentas = g.Sum(d => d.Cantidad * d.PrecioUnitario)
                })
                .OrderByDescending(p => p.CantidadVendida)
                .Take(10)
                .ToList();

            model.PlatosMasVendidos = platosMasVendidos;

            // ✅ Logging para debugging
            Console.WriteLine("\n========== PLATOS MÁS VENDIDOS ==========");
            Console.WriteLine($"Total de platos encontrados: {platosMasVendidos.Count}");
            foreach (var plato in platosMasVendidos)
            {
                Console.WriteLine($"  {plato.NombrePlato}: {plato.CantidadVendida} unidades - Bs. {plato.TotalVentas:N2}");
            }
            Console.WriteLine("==========================================\n");

            // Cargar datos para filtros
            ViewBag.Clientes = await _context.Clientes
                .Where(c => c.Estado == true)
                .OrderBy(c => c.NombreCompleto)
                .Select(c => new { c.IdCliente, c.NombreCompleto })
                .ToListAsync();

            ViewBag.Estados = new[] { "Pendiente", "Confirmado", "En Proceso", "Completado", "Cancelado" };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> ExportarPdf(DateTime? fechaDesde, DateTime? fechaHasta, string estado, int? idCliente)
        {
            try
            {
                var model = new ReportePedidosViewModel
                {
                    FechaDesde = fechaDesde ?? DateTime.Now.AddMonths(-1),
                    FechaHasta = fechaHasta ?? DateTime.Now,
                    Estado = estado,
                    IdCliente = idCliente
                };

                var query = _context.Pedidos
                    .Include(p => p.IdClienteNavigation)
                    .Include(p => p.DetallePedidos)
                        .ThenInclude(d => d.Plato)
                    .AsQueryable();

                if (model.FechaDesde.HasValue)
                    query = query.Where(p => p.FechaEvento >= model.FechaDesde.Value);

                if (model.FechaHasta.HasValue)
                    query = query.Where(p => p.FechaEvento <= model.FechaHasta.Value);

                if (!string.IsNullOrEmpty(estado))
                    query = query.Where(p => p.Estado == estado);

                if (idCliente.HasValue)
                    query = query.Where(p => p.IdCliente == idCliente.Value);

                var pedidos = await query.OrderByDescending(p => p.IdPedido).ToListAsync();

                model.Pedidos = pedidos.Select(p => new PedidoReporteItem
                {
                    IdPedido = p.IdPedido,
                    Cliente = p.IdClienteNavigation?.NombreCompleto ?? "N/A",
                    FechaEvento = p.FechaEvento,
                    Estado = p.Estado,
                    UbicacionEvento = p.UbicacionEvento ?? "N/A",
                    Total = p.Total,
                    CantidadPlatos = p.DetallePedidos?.Sum(d => d.Cantidad) ?? 0
                }).ToList();

                model.TotalPedidos = model.Pedidos.Count;
                model.TotalVentas = model.Pedidos.Sum(p => p.Total);
                model.PromedioVenta = model.TotalPedidos > 0 ? (model.TotalVentas / model.TotalPedidos) : 0m;
                model.PedidosPorEstado = model.Pedidos.GroupBy(p => p.Estado).ToDictionary(g => g.Key, g => g.Count());

                // ✅ Incluir platos más vendidos en el PDF
                model.PlatosMasVendidos = pedidos
                    .SelectMany(p => p.DetallePedidos)
                    .Where(d => d.Plato != null)
                    .GroupBy(d => new { d.IdPlato, d.Plato.Nombre })
                    .Select(g => new PlatoVendidoItem
                    {
                        IdPlato = g.Key.IdPlato,
                        NombrePlato = g.Key.Nombre ?? "Sin nombre",
                        CantidadVendida = g.Sum(d => d.Cantidad),
                        TotalVentas = g.Sum(d => d.Cantidad * d.PrecioUnitario)
                    })
                    .OrderByDescending(p => p.CantidadVendida)
                    .Take(10)
                    .ToList();

                var html = GenerarHtmlPdfPedidos(model);
                var converter = HttpContext.RequestServices.GetService(typeof(DinkToPdf.Contracts.IConverter)) as DinkToPdf.Contracts.IConverter;

                if (converter == null)
                {
                    TempData["Error"] = "El servicio de conversión PDF no está configurado.";
                    return RedirectToAction(nameof(Index), new { fechaDesde, fechaHasta, estado, idCliente });
                }

                var globalSettings = new DinkToPdf.GlobalSettings
                {
                    ColorMode = DinkToPdf.ColorMode.Color,
                    Orientation = DinkToPdf.Orientation.Portrait,
                    PaperSize = DinkToPdf.PaperKind.A4,
                    Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
                    DocumentTitle = "Reporte de Pedidos",
                    DPI = 96
                };

                var objectSettings = new DinkToPdf.ObjectSettings
                {
                    PagesCount = true,
                    HtmlContent = html,
                    WebSettings = {
                        DefaultEncoding = "utf-8",
                        EnableJavascript = false,
                        LoadImages = false,
                        PrintMediaType = true
                    },
                    UseLocalLinks = true
                };

                var pdf = new DinkToPdf.HtmlToPdfDocument
                {
                    GlobalSettings = globalSettings,
                    Objects = { objectSettings }
                };

                byte[] file = await Task.Run(() => converter.Convert(pdf));
                string fileName = $"ReportePedidos_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                return File(file, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al generar PDF: {ex.Message}");
                TempData["Error"] = $"Error al generar el PDF: {ex.Message}";
                return RedirectToAction(nameof(Index), new { fechaDesde, fechaHasta, estado, idCliente });
            }
        }

        private string GenerarHtmlPdfPedidos(ReportePedidosViewModel model)
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("<!DOCTYPE html><html><head><meta charset='UTF-8'><style>");
            sb.AppendLine("body { font-family: Arial; font-size: 10px; padding: 15px; }");
            sb.AppendLine("h1 { font-size: 16px; text-align: center; margin-bottom: 8px; }");
            sb.AppendLine("h2 { font-size: 12px; margin: 15px 0 8px 0; border-bottom: 1px solid #333; }");
            sb.AppendLine("table { width: 100%; border-collapse: collapse; margin-bottom: 15px; }");
            sb.AppendLine("th { background: #667eea; color: white; padding: 5px; font-size: 9px; }");
            sb.AppendLine("td { padding: 4px; border-bottom: 1px solid #ddd; font-size: 8px; }");
            sb.AppendLine(".badge { padding: 2px 6px; border-radius: 2px; }");
            sb.AppendLine(".badge-success { background: #28a745; color: white; }");
            sb.AppendLine(".badge-warning { background: #ffc107; }");
            sb.AppendLine(".badge-danger { background: #dc3545; color: white; }");
            sb.AppendLine(".badge-info { background: #17a2b8; color: white; }");
            sb.AppendLine(".text-center { text-align: center; }");
            sb.AppendLine(".text-right { text-align: right; }");
            sb.AppendLine("</style></head><body>");

            sb.AppendLine("<h1>REPORTE DE PEDIDOS</h1>");
            sb.AppendLine($"<p style='text-align:center; margin-bottom: 15px;'>Período: {model.FechaDesde?.ToString("dd/MM/yyyy")} - {model.FechaHasta?.ToString("dd/MM/yyyy")}</p>");

            // Estadísticas
            sb.AppendLine("<table><tr>");
            sb.AppendLine($"<td style='text-align:center; border: 1px solid #ddd; padding: 10px;'><b>{model.TotalPedidos}</b><br>Pedidos</td>");
            sb.AppendLine($"<td style='text-align:center; border: 1px solid #ddd; padding: 10px;'><b>Bs. {model.TotalVentas:N2}</b><br>Ventas</td>");
            sb.AppendLine($"<td style='text-align:center; border: 1px solid #ddd; padding: 10px;'><b>Bs. {model.PromedioVenta:N2}</b><br>Promedio</td>");
            sb.AppendLine("</tr></table>");

            // ✅ NUEVO: Platos más vendidos en el PDF
            if (model.PlatosMasVendidos != null && model.PlatosMasVendidos.Any())
            {
                sb.AppendLine("<h2>Top 10 Platos Más Vendidos</h2>");
                sb.AppendLine("<table><tr><th>Posición</th><th>Plato</th><th>Cantidad</th><th>Total Ventas</th></tr>");
                int posicion = 1;
                foreach (var plato in model.PlatosMasVendidos)
                {
                    sb.AppendLine("<tr>");
                    sb.AppendLine($"<td class='text-center'><b>#{posicion}</b></td>");
                    sb.AppendLine($"<td>{plato.NombrePlato}</td>");
                    sb.AppendLine($"<td class='text-center'>{plato.CantidadVendida} unidades</td>");
                    sb.AppendLine($"<td class='text-right'>Bs. {plato.TotalVentas:N2}</td>");
                    sb.AppendLine("</tr>");
                    posicion++;
                }
                sb.AppendLine("</table>");
            }

            // Tabla de pedidos
            var pedidosParaPdf = model.Pedidos.Take(50).ToList();
            sb.AppendLine($"<h2>Listado de Pedidos (Mostrando {pedidosParaPdf.Count} de {model.TotalPedidos})</h2>");
            sb.AppendLine("<table>");
            sb.AppendLine("<tr><th>ID</th><th>Cliente</th><th>Fecha</th><th>Estado</th><th>Ubicación</th><th>Platos</th><th>Total</th></tr>");

            foreach (var p in pedidosParaPdf)
            {
                string badgeClass = p.Estado == "Completado" ? "badge-success" :
                                   p.Estado == "Pendiente" ? "badge-warning" :
                                   p.Estado == "Cancelado" ? "badge-danger" : "badge-info";

                sb.AppendLine("<tr>");
                sb.AppendLine($"<td class='text-center'>#{p.IdPedido}</td>");
                sb.AppendLine($"<td>{p.Cliente}</td>");
                sb.AppendLine($"<td>{p.FechaEvento:dd/MM/yyyy}</td>");
                sb.AppendLine($"<td class='text-center'><span class='badge {badgeClass}'>{p.Estado}</span></td>");
                sb.AppendLine($"<td>{p.UbicacionEvento}</td>");
                sb.AppendLine($"<td class='text-center'>{p.CantidadPlatos}</td>");
                sb.AppendLine($"<td class='text-right'>Bs. {p.Total:N2}</td>");
                sb.AppendLine("</tr>");
            }

            sb.AppendLine("</table>");
            sb.AppendLine($"<p style='text-align:center; font-size:8px; margin-top:20px;'>Generado: {DateTime.Now:dd/MM/yyyy HH:mm}</p>");
            sb.AppendLine("</body></html>");

            return sb.ToString();
        }

        public async Task<IActionResult> ExportarExcel(DateTime? fechaDesde, DateTime? fechaHasta, string estado, int? idCliente)
        {
            var query = _context.Pedidos
                .Include(p => p.IdClienteNavigation)
                .Include(p => p.DetallePedidos)
                .AsQueryable();

            if (fechaDesde.HasValue)
                query = query.Where(p => p.FechaEvento >= fechaDesde.Value);

            if (fechaHasta.HasValue)
                query = query.Where(p => p.FechaEvento <= fechaHasta.Value);

            if (!string.IsNullOrEmpty(estado))
                query = query.Where(p => p.Estado == estado);

            if (idCliente.HasValue)
                query = query.Where(p => p.IdCliente == idCliente.Value);

            var pedidos = await query.OrderByDescending(p => p.IdPedido).ToListAsync();

            var csv = "ID,Cliente,Fecha Evento,Estado,Ubicación,Total,Cantidad Platos\n";
            foreach (var p in pedidos)
            {
                csv += $"{p.IdPedido},{p.IdClienteNavigation?.NombreCompleto},{p.FechaEvento:yyyy-MM-dd}," +
                       $"{p.Estado},{p.UbicacionEvento},{p.Total},{p.DetallePedidos?.Sum(d => d.Cantidad)}\n";
            }

            return File(System.Text.Encoding.UTF8.GetBytes(csv), "text/csv", $"ReportePedidos_{DateTime.Now:yyyyMMdd}.csv");
        }
    }
}