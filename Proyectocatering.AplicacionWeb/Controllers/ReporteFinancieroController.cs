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
    [Authorize(Roles = "Administrador,Cajero")]
    public class ReporteFinancieroController : Controller
    {
        private readonly CateringMgContext _context;

        public ReporteFinancieroController(CateringMgContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(DateTime? fechaDesde, DateTime? fechaHasta, int? idTipoPago, string estado)
        {
            // ✅ DEBUGGING: Agregar logs para verificar datos
            Console.WriteLine("\n========== INICIO Reporte Financiero ==========");

            var model = new ReporteFinancieroViewModel
            {
                FechaDesde = fechaDesde ?? DateTime.Now.AddMonths(-1),
                FechaHasta = fechaHasta ?? DateTime.Now,
                IdTipoPago = idTipoPago,
                Estado = estado
            };

            var query = _context.Pagos
                .Include(p => p.IdPedidoNavigation)
                    .ThenInclude(ped => ped.IdClienteNavigation)
                .Include(p => p.IdTipoPagoNavigation)
                .AsQueryable();

            // ✅ Verificar todos los pagos ANTES de filtrar
            var todosPagos = await _context.Pagos
                .Include(p => p.IdTipoPagoNavigation)
                .ToListAsync();

            Console.WriteLine($"\n📊 TOTAL DE PAGOS EN BD: {todosPagos.Count}");
            Console.WriteLine("\n--- Distribución por Tipo de Pago ---");
            var distribucion = todosPagos
                .GroupBy(p => p.IdTipoPagoNavigation?.Nombre ?? "Sin tipo")
                .Select(g => new { Tipo = g.Key, Cantidad = g.Count(), Total = g.Sum(p => p.Monto) });

            foreach (var d in distribucion)
            {
                Console.WriteLine($"  {d.Tipo}: {d.Cantidad} pagos - Bs. {d.Total:N2}");
            }

            Console.WriteLine("\n--- Distribución por Estado ---");
            var porEstado = todosPagos
                .GroupBy(p => p.Estado ?? "Sin estado")
                .Select(g => new { Estado = g.Key, Cantidad = g.Count(), Total = g.Sum(p => p.Monto) });

            foreach (var e in porEstado)
            {
                Console.WriteLine($"  {e.Estado}: {e.Cantidad} pagos - Bs. {e.Total:N2}");
            }

            // Aplicar filtros
            if (model.FechaDesde.HasValue)
            {
                query = query.Where(p => p.FechaPago >= model.FechaDesde.Value);
                Console.WriteLine($"\n🔍 Filtro FechaDesde: {model.FechaDesde.Value:dd/MM/yyyy}");
            }

            if (model.FechaHasta.HasValue)
            {
                query = query.Where(p => p.FechaPago <= model.FechaHasta.Value);
                Console.WriteLine($"🔍 Filtro FechaHasta: {model.FechaHasta.Value:dd/MM/yyyy}");
            }

            if (idTipoPago.HasValue)
            {
                query = query.Where(p => p.IdTipoPago == idTipoPago.Value);
                Console.WriteLine($"🔍 Filtro IdTipoPago: {idTipoPago.Value}");
            }

            if (!string.IsNullOrEmpty(estado))
            {
                query = query.Where(p => p.Estado == estado);
                Console.WriteLine($"🔍 Filtro Estado: {estado}");
            }

            var pagos = await query.OrderByDescending(p => p.FechaPago).ToListAsync();

            Console.WriteLine($"\n✅ PAGOS DESPUÉS DE FILTROS: {pagos.Count}");

            // Mapear a items del reporte
            model.Pagos = pagos.Select(p => new PagoReporteItem
            {
                IdPago = p.IdPago,
                IdPedido = p.IdPedido,
                Cliente = p.IdPedidoNavigation?.IdClienteNavigation?.NombreCompleto ?? "N/A",
                Monto = p.Monto,
                FechaPago = p.FechaPago ?? DateTime.Now,
                TipoPago = p.IdTipoPagoNavigation?.Nombre ?? "N/A",
                Estado = p.Estado ?? "Sin estado"
            }).ToList();

            // ✅ CORRECCIÓN: Estadísticas - Incluir TODOS los estados válidos
            model.TotalPagos = model.Pagos.Count;

            // Considerar tanto "Completado" como "Pagado" como ingresos válidos
            var estadosValidos = new[] { "Completado", "Pagado", "Confirmado" };
            model.TotalIngresos = model.Pagos
                .Where(p => estadosValidos.Contains(p.Estado))
                .Sum(p => p.Monto);

            model.TotalPendiente = model.Pagos
                .Where(p => p.Estado == "Pendiente")
                .Sum(p => p.Monto);

            Console.WriteLine($"\n💰 ESTADÍSTICAS:");
            Console.WriteLine($"  Total Ingresos: Bs. {model.TotalIngresos:N2}");
            Console.WriteLine($"  Total Pendiente: Bs. {model.TotalPendiente:N2}");
            Console.WriteLine($"  Total Pagos: {model.TotalPagos}");

            // ✅ CORRECCIÓN: Ingresos por tipo de pago - usar estados válidos
            model.IngresosPorTipoPago = model.Pagos
                .Where(p => estadosValidos.Contains(p.Estado))
                .GroupBy(p => p.TipoPago)
                .ToDictionary(g => g.Key, g => g.Sum(p => p.Monto));

            Console.WriteLine("\n📈 INGRESOS POR TIPO DE PAGO:");
            foreach (var item in model.IngresosPorTipoPago)
            {
                Console.WriteLine($"  {item.Key}: Bs. {item.Value:N2}");
            }

            // Ingresos por mes
            model.IngresosPorMes = model.Pagos
                .Where(p => estadosValidos.Contains(p.Estado))
                .GroupBy(p => p.FechaPago.ToString("yyyy-MM"))
                .ToDictionary(g => g.Key, g => g.Sum(p => p.Monto));

            Console.WriteLine("========== FIN Reporte Financiero ==========\n");

            // Cargar datos para filtros
            ViewBag.TiposPago = await _context.TipoPagos
                .Select(t => new { t.IdTipoPago, t.Nombre })
                .ToListAsync();

            // ✅ Incluir todos los estados posibles encontrados en la BD
            var estadosEnBD = await _context.Pagos
                .Where(p => !string.IsNullOrEmpty(p.Estado))
                .Select(p => p.Estado)
                .Distinct()
                .ToListAsync();

            ViewBag.Estados = estadosEnBD.Any() ? estadosEnBD : new[] { "Pendiente", "Completado", "Cancelado" }.ToList();

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> ExportarPdf(DateTime? fechaDesde, DateTime? fechaHasta, int? idTipoPago, string estado)
        {
            try
            {
                var model = new ReporteFinancieroViewModel
                {
                    FechaDesde = fechaDesde ?? DateTime.Now.AddMonths(-1),
                    FechaHasta = fechaHasta ?? DateTime.Now,
                    IdTipoPago = idTipoPago,
                    Estado = estado
                };

                var query = _context.Pagos
                    .Include(p => p.IdPedidoNavigation)
                        .ThenInclude(ped => ped.IdClienteNavigation)
                    .Include(p => p.IdTipoPagoNavigation)
                    .AsQueryable();

                if (model.FechaDesde.HasValue)
                    query = query.Where(p => p.FechaPago >= model.FechaDesde.Value);

                if (model.FechaHasta.HasValue)
                    query = query.Where(p => p.FechaPago <= model.FechaHasta.Value);

                if (idTipoPago.HasValue)
                    query = query.Where(p => p.IdTipoPago == idTipoPago.Value);

                if (!string.IsNullOrEmpty(estado))
                    query = query.Where(p => p.Estado == estado);

                var pagos = await query.OrderByDescending(p => p.FechaPago).ToListAsync();

                model.Pagos = pagos.Select(p => new PagoReporteItem
                {
                    IdPago = p.IdPago,
                    IdPedido = p.IdPedido,
                    Cliente = p.IdPedidoNavigation?.IdClienteNavigation?.NombreCompleto ?? "N/A",
                    Monto = p.Monto,
                    FechaPago = p.FechaPago ?? DateTime.Now,
                    TipoPago = p.IdTipoPagoNavigation?.Nombre ?? "N/A",
                    Estado = p.Estado ?? "Sin estado"
                }).ToList();

                model.TotalPagos = model.Pagos.Count;

                // ✅ Estados válidos para el PDF también
                var estadosValidos = new[] { "Completado", "Pagado", "Confirmado" };
                model.TotalIngresos = model.Pagos
                    .Where(p => estadosValidos.Contains(p.Estado))
                    .Sum(p => p.Monto);

                model.TotalPendiente = model.Pagos
                    .Where(p => p.Estado == "Pendiente")
                    .Sum(p => p.Monto);

                model.IngresosPorTipoPago = model.Pagos
                    .Where(p => estadosValidos.Contains(p.Estado))
                    .GroupBy(p => p.TipoPago)
                    .ToDictionary(g => g.Key, g => g.Sum(p => p.Monto));

                var html = GenerarHtmlPdfFinanciero(model);
                var converter = HttpContext.RequestServices.GetService(typeof(DinkToPdf.Contracts.IConverter)) as DinkToPdf.Contracts.IConverter;

                if (converter == null)
                {
                    TempData["Error"] = "El servicio de conversión PDF no está configurado.";
                    return RedirectToAction(nameof(Index), new { fechaDesde, fechaHasta, idTipoPago, estado });
                }

                var globalSettings = new DinkToPdf.GlobalSettings
                {
                    ColorMode = DinkToPdf.ColorMode.Color,
                    Orientation = DinkToPdf.Orientation.Portrait,
                    PaperSize = DinkToPdf.PaperKind.A4,
                    Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
                    DocumentTitle = "Reporte Financiero",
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
                string fileName = $"ReporteFinanciero_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                return File(file, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al generar PDF: {ex.Message}");
                TempData["Error"] = $"Error al generar el PDF: {ex.Message}";
                return RedirectToAction(nameof(Index), new { fechaDesde, fechaHasta, idTipoPago, estado });
            }
        }

        private string GenerarHtmlPdfFinanciero(ReporteFinancieroViewModel model)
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
            sb.AppendLine(".text-center { text-align: center; }");
            sb.AppendLine(".text-right { text-align: right; }");
            sb.AppendLine("</style></head><body>");

            sb.AppendLine("<h1>REPORTE FINANCIERO</h1>");
            sb.AppendLine($"<p style='text-align:center; margin-bottom: 15px;'>Período: {model.FechaDesde?.ToString("dd/MM/yyyy")} - {model.FechaHasta?.ToString("dd/MM/yyyy")}</p>");

            sb.AppendLine("<table><tr>");
            sb.AppendLine($"<td style='text-align:center; border: 1px solid #ddd; padding: 10px;'><b>Bs. {model.TotalIngresos:N2}</b><br>Ingresos</td>");
            sb.AppendLine($"<td style='text-align:center; border: 1px solid #ddd; padding: 10px;'><b>Bs. {model.TotalPendiente:N2}</b><br>Pendiente</td>");
            sb.AppendLine($"<td style='text-align:center; border: 1px solid #ddd; padding: 10px;'><b>{model.TotalPagos}</b><br>Pagos</td>");
            sb.AppendLine("</tr></table>");

            if (model.IngresosPorTipoPago.Any())
            {
                sb.AppendLine("<h2>Ingresos por Tipo de Pago</h2>");
                sb.AppendLine("<table><tr><th>Tipo</th><th class='text-right'>Monto</th></tr>");
                foreach (var item in model.IngresosPorTipoPago.OrderByDescending(x => x.Value))
                {
                    sb.AppendLine($"<tr><td>{item.Key}</td><td class='text-right'>Bs. {item.Value:N2}</td></tr>");
                }
                sb.AppendLine("</table>");
            }

            var pagosParaPdf = model.Pagos.Take(30).ToList();
            sb.AppendLine($"<h2>Detalle de Pagos (Últimos {pagosParaPdf.Count})</h2>");
            sb.AppendLine("<table>");
            sb.AppendLine("<tr><th>ID</th><th>Pedido</th><th>Cliente</th><th>Monto</th><th>Fecha</th><th>Tipo</th><th>Estado</th></tr>");

            foreach (var p in pagosParaPdf)
            {
                string badgeClass = (p.Estado == "Completado" || p.Estado == "Pagado" || p.Estado == "Confirmado") ? "badge-success" :
                                   p.Estado == "Pendiente" ? "badge-warning" : "badge-danger";

                sb.AppendLine("<tr>");
                sb.AppendLine($"<td class='text-center'>#{p.IdPago}</td>");
                sb.AppendLine($"<td class='text-center'>{p.IdPedido}</td>");
                sb.AppendLine($"<td>{p.Cliente}</td>");
                sb.AppendLine($"<td class='text-right'>Bs. {p.Monto:N2}</td>");
                sb.AppendLine($"<td>{p.FechaPago:dd/MM/yyyy}</td>");
                sb.AppendLine($"<td>{p.TipoPago}</td>");
                sb.AppendLine($"<td class='text-center'><span class='badge {badgeClass}'>{p.Estado}</span></td>");
                sb.AppendLine("</tr>");
            }

            sb.AppendLine("</table>");
            sb.AppendLine($"<p style='text-align:center; font-size:8px; margin-top:20px;'>Generado: {DateTime.Now:dd/MM/yyyy HH:mm}</p>");
            sb.AppendLine("</body></html>");

            return sb.ToString();
        }

        public async Task<IActionResult> ExportarExcel(DateTime? fechaDesde, DateTime? fechaHasta, int? idTipoPago, string estado)
        {
            var query = _context.Pagos
                .Include(p => p.IdPedidoNavigation)
                    .ThenInclude(ped => ped.IdClienteNavigation)
                .Include(p => p.IdTipoPagoNavigation)
                .AsQueryable();

            if (fechaDesde.HasValue)
                query = query.Where(p => p.FechaPago >= fechaDesde.Value);

            if (fechaHasta.HasValue)
                query = query.Where(p => p.FechaPago <= fechaHasta.Value);

            if (idTipoPago.HasValue)
                query = query.Where(p => p.IdTipoPago == idTipoPago.Value);

            if (!string.IsNullOrEmpty(estado))
                query = query.Where(p => p.Estado == estado);

            var pagos = await query.OrderByDescending(p => p.FechaPago).ToListAsync();

            var csv = "ID,ID Pedido,Cliente,Monto,Fecha Pago,Tipo Pago,Estado\n";
            foreach (var p in pagos)
            {
                csv += $"{p.IdPago},{p.IdPedido},{p.IdPedidoNavigation?.IdClienteNavigation?.NombreCompleto}," +
                       $"{p.Monto},{p.FechaPago:yyyy-MM-dd},{p.IdTipoPagoNavigation?.Nombre},{p.Estado}\n";
            }

            return File(System.Text.Encoding.UTF8.GetBytes(csv), "text/csv", "ReporteFinanciero.csv");
        }
    }
}