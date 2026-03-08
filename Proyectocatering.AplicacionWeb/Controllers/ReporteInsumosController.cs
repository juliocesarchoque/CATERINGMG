using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyectocatering.AplicacionWeb.Models;
using Proyectocatering.DAL.DBCONTEXT;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Proyectocatering.AplicacionWeb.Controllers
{
    public class ReporteInsumosController : Controller
    {
        private readonly CateringMgContext _context;

        public ReporteInsumosController(CateringMgContext context)
        {
            _context = context;
        }

        public IActionResult Index(DateTime? fechaDesde, DateTime? fechaHasta, string tipoMovimiento, int? idInsumo)
        {
            // Establecer fechas por defecto si no se proporcionan
            if (!fechaDesde.HasValue)
                fechaDesde = DateTime.Now.AddMonths(-1);

            if (!fechaHasta.HasValue)
                fechaHasta = DateTime.Now;

            // Construir query base
            var query = _context.MovimientoInsumos
                .Include(m => m.IdInsumoNavigation)
                .Include(m => m.IdEmpleadoNavigation)
                .Where(m => m.FechaMovimiento >= fechaDesde && m.FechaMovimiento <= fechaHasta)
                .AsQueryable();

            // Aplicar filtros
            if (!string.IsNullOrEmpty(tipoMovimiento))
            {
                query = query.Where(m => m.TipoMovimiento == tipoMovimiento);
            }

            if (idInsumo.HasValue && idInsumo.Value > 0)
            {
                query = query.Where(m => m.IdInsumo == idInsumo.Value);
            }

            var movimientos = query
                .OrderByDescending(m => m.FechaMovimiento)
                .Select(m => new MovimientoInsumoDto
                {
                    IdMovimiento = m.IdMovimiento,
                    FechaMovimiento = m.FechaMovimiento,
                    TipoMovimiento = m.TipoMovimiento,
                    Insumo = m.IdInsumoNavigation.Nombre,
                    Empleado = m.IdEmpleadoNavigation.NombreCompleto,
                    Cantidad = m.Cantidad,
                    PrecioUnitario = m.PrecioUnitario,
                    Total = m.PrecioUnitario * m.Cantidad,
                    Descripcion = m.Descripcion ?? "Sin descripción"
                })
                .ToList();

            // Obtener resumen de insumos
            var insumos = _context.Insumos
                .Where(i => i.Activo == true)
                .Select(i => new InsumoResumenDto
                {
                    IdInsumo = i.IdInsumo,
                    Nombre = i.Nombre,
                    UnidadMedida = i.UnidadMedida,
                    StockActual = i.StockActual ?? 0,
                    StockMinimo = i.StockMinimo ?? 0,
                    StockBajo = i.StockActual < i.StockMinimo,
                    TotalIngresos = _context.MovimientoInsumos
                        .Where(m => m.IdInsumo == i.IdInsumo
                            && m.TipoMovimiento == "Ingreso"
                            && m.FechaMovimiento >= fechaDesde
                            && m.FechaMovimiento <= fechaHasta)
                        .Sum(m => (decimal?)m.Cantidad) ?? 0,
                    TotalSalidas = _context.MovimientoInsumos
                        .Where(m => m.IdInsumo == i.IdInsumo
                            && m.TipoMovimiento == "Salida"
                            && m.FechaMovimiento >= fechaDesde
                            && m.FechaMovimiento <= fechaHasta)
                        .Sum(m => (decimal?)m.Cantidad) ?? 0
                })
                .ToList();

            var model = new ReporteInsumosViewModel
            {
                FechaDesde = fechaDesde,
                FechaHasta = fechaHasta,
                TipoMovimiento = tipoMovimiento,
                IdInsumo = idInsumo,
                Movimientos = movimientos,
                Insumos = insumos,
                TotalMovimientos = movimientos.Count,
                TotalIngresos = movimientos.Where(m => m.TipoMovimiento == "Ingreso").Sum(m => m.Cantidad),
                TotalSalidas = movimientos.Where(m => m.TipoMovimiento == "Salida").Sum(m => m.Cantidad),
                InsumosConStockBajo = insumos.Count(i => i.StockBajo)
            };

            // Datos para filtros
            ViewBag.TiposMovimiento = new[] { "Ingreso", "Salida" };
            ViewBag.Insumos = _context.Insumos
                .Where(i => i.Activo == true)
                .Select(i => new { i.IdInsumo, i.Nombre })
                .ToList();

            return View(model);
        }

        /// <summary>
        /// Exportar a CSV (Excel) con todos los campos incluyendo descripción
        /// </summary>
        public IActionResult ExportarExcel(DateTime? fechaDesde, DateTime? fechaHasta, string tipoMovimiento, int? idInsumo)
        {
            // Establecer fechas por defecto
            if (!fechaDesde.HasValue)
                fechaDesde = DateTime.Now.AddMonths(-1);

            if (!fechaHasta.HasValue)
                fechaHasta = DateTime.Now;

            // Construir query
            var query = _context.MovimientoInsumos
                .Include(m => m.IdInsumoNavigation)
                .Include(m => m.IdEmpleadoNavigation)
                .Where(m => m.FechaMovimiento >= fechaDesde && m.FechaMovimiento <= fechaHasta)
                .AsQueryable();

            if (!string.IsNullOrEmpty(tipoMovimiento))
                query = query.Where(m => m.TipoMovimiento == tipoMovimiento);

            if (idInsumo.HasValue && idInsumo.Value > 0)
                query = query.Where(m => m.IdInsumo == idInsumo.Value);

            var movimientos = query
                .OrderByDescending(m => m.FechaMovimiento)
                .ToList();

            // Crear CSV con todos los campos
            var csv = new StringBuilder();

            // ✅ ENCABEZADOS CON TODOS LOS CAMPOS
            csv.AppendLine("ID,Fecha,Hora,Tipo Movimiento,Insumo,Unidad Medida,Empleado,Cantidad,Precio Unitario,Total,Descripción");

            foreach (var mov in movimientos)
            {
                var insumo = mov.IdInsumoNavigation;
                var empleado = mov.IdEmpleadoNavigation;
                var precioUnitario = mov.PrecioUnitario?.ToString("F2") ?? "0.00";
                var total = mov.PrecioUnitario.HasValue
                    ? (mov.PrecioUnitario.Value * mov.Cantidad).ToString("F2")
                    : "0.00";

                // Limpiar descripción para CSV (eliminar comas y saltos de línea)
                var descripcion = (mov.Descripcion ?? "Sin descripción")
                    .Replace(",", ";")
                    .Replace("\n", " ")
                    .Replace("\r", "");

                // ✅ AGREGAR TODOS LOS CAMPOS
                csv.AppendLine(string.Join(",",
                    mov.IdMovimiento,
                    mov.FechaMovimiento.ToString("dd/MM/yyyy"),
                    mov.FechaMovimiento.ToString("HH:mm:ss"),
                    mov.TipoMovimiento,
                    $"\"{insumo?.Nombre ?? "N/A"}\"",
                    $"\"{insumo?.UnidadMedida ?? "N/A"}\"",
                    $"\"{empleado?.NombreCompleto ?? "N/A"}\"",
                    mov.Cantidad.ToString("F2"),
                    precioUnitario,
                    total,
                    $"\"{descripcion}\""
                ));
            }

            // Agregar resumen al final
            csv.AppendLine();
            csv.AppendLine("RESUMEN DEL PERÍODO");
            csv.AppendLine($"Fecha desde:,{fechaDesde:dd/MM/yyyy}");
            csv.AppendLine($"Fecha hasta:,{fechaHasta:dd/MM/yyyy}");
            csv.AppendLine($"Total movimientos:,{movimientos.Count}");
            csv.AppendLine($"Total ingresos:,{movimientos.Where(m => m.TipoMovimiento == "Ingreso").Sum(m => m.Cantidad):F2}");
            csv.AppendLine($"Total salidas:,{movimientos.Where(m => m.TipoMovimiento == "Salida").Sum(m => m.Cantidad):F2}");

            var fileName = $"Reporte_Insumos_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            var bytes = Encoding.UTF8.GetBytes(csv.ToString());

            return File(bytes, "text/csv", fileName);
        }

        /// <summary>
        /// Exportar a PDF usando DinkToPdf (igual que el financiero)
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> ExportarPdf(DateTime? fechaDesde, DateTime? fechaHasta, string tipoMovimiento, int? idInsumo)
        {
            try
            {
                // Establecer fechas por defecto
                if (!fechaDesde.HasValue)
                    fechaDesde = DateTime.Now.AddMonths(-1);

                if (!fechaHasta.HasValue)
                    fechaHasta = DateTime.Now;

                // Construir query
                var query = _context.MovimientoInsumos
                    .Include(m => m.IdInsumoNavigation)
                    .Include(m => m.IdEmpleadoNavigation)
                    .Where(m => m.FechaMovimiento >= fechaDesde && m.FechaMovimiento <= fechaHasta)
                    .AsQueryable();

                if (!string.IsNullOrEmpty(tipoMovimiento))
                    query = query.Where(m => m.TipoMovimiento == tipoMovimiento);

                if (idInsumo.HasValue && idInsumo.Value > 0)
                    query = query.Where(m => m.IdInsumo == idInsumo.Value);

                var movimientos = await query
                    .OrderByDescending(m => m.FechaMovimiento)
                    .Select(m => new MovimientoInsumoDto
                    {
                        IdMovimiento = m.IdMovimiento,
                        FechaMovimiento = m.FechaMovimiento,
                        TipoMovimiento = m.TipoMovimiento,
                        Insumo = m.IdInsumoNavigation.Nombre,
                        UnidadMedida = m.IdInsumoNavigation.UnidadMedida,
                        Empleado = m.IdEmpleadoNavigation.NombreCompleto,
                        Cantidad = m.Cantidad,
                        PrecioUnitario = m.PrecioUnitario,
                        Total = m.PrecioUnitario * m.Cantidad,
                        Descripcion = m.Descripcion ?? "Sin descripción"
                    })
                    .ToListAsync();

                // Calcular resumen
                var insumos = await _context.Insumos
                    .Where(i => i.Activo == true)
                    .Select(i => new InsumoResumenDto
                    {
                        IdInsumo = i.IdInsumo,
                        Nombre = i.Nombre,
                        UnidadMedida = i.UnidadMedida,
                        StockActual = i.StockActual ?? 0,
                        StockMinimo = i.StockMinimo ?? 0,
                        StockBajo = i.StockActual < i.StockMinimo
                    })
                    .ToListAsync();

                var model = new ReporteInsumosViewModel
                {
                    FechaDesde = fechaDesde,
                    FechaHasta = fechaHasta,
                    TipoMovimiento = tipoMovimiento,
                    IdInsumo = idInsumo,
                    Movimientos = movimientos,
                    Insumos = insumos,
                    TotalMovimientos = movimientos.Count,
                    TotalIngresos = movimientos.Where(m => m.TipoMovimiento == "Ingreso").Sum(m => m.Cantidad),
                    TotalSalidas = movimientos.Where(m => m.TipoMovimiento == "Salida").Sum(m => m.Cantidad),
                    InsumosConStockBajo = insumos.Count(i => i.StockBajo)
                };

                // Generar HTML
                var html = GenerarHtmlPdfInsumos(model);

                // Obtener el servicio de conversión PDF
                var converter = HttpContext.RequestServices.GetService(typeof(DinkToPdf.Contracts.IConverter)) as DinkToPdf.Contracts.IConverter;

                if (converter == null)
                {
                    TempData["Error"] = "El servicio de conversión PDF no está configurado.";
                    return RedirectToAction(nameof(Index), new { fechaDesde, fechaHasta, tipoMovimiento, idInsumo });
                }

                var globalSettings = new DinkToPdf.GlobalSettings
                {
                    ColorMode = DinkToPdf.ColorMode.Color,
                    Orientation = DinkToPdf.Orientation.Landscape, // Landscape para más columnas
                    PaperSize = DinkToPdf.PaperKind.A4,
                    Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
                    DocumentTitle = "Reporte de Insumos",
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
                string fileName = $"ReporteInsumos_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                return File(file, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al generar PDF: {ex.Message}");
                TempData["Error"] = $"Error al generar el PDF: {ex.Message}";
                return RedirectToAction(nameof(Index), new { fechaDesde, fechaHasta, tipoMovimiento, idInsumo });
            }
        }

        /// <summary>
        /// Generar HTML para el PDF con todos los campos incluida la descripción
        /// </summary>
        private string GenerarHtmlPdfInsumos(ReporteInsumosViewModel model)
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("<!DOCTYPE html><html><head><meta charset='UTF-8'><style>");
            sb.AppendLine("body { font-family: Arial; font-size: 9px; padding: 15px; }");
            sb.AppendLine("h1 { font-size: 16px; text-align: center; margin-bottom: 8px; }");
            sb.AppendLine("h2 { font-size: 12px; margin: 15px 0 8px 0; border-bottom: 1px solid #333; }");
            sb.AppendLine("table { width: 100%; border-collapse: collapse; margin-bottom: 15px; }");
            sb.AppendLine("th { background: #667eea; color: white; padding: 5px; font-size: 8px; }");
            sb.AppendLine("td { padding: 4px; border-bottom: 1px solid #ddd; font-size: 7px; }");
            sb.AppendLine(".badge { padding: 2px 6px; border-radius: 2px; font-size: 7px; }");
            sb.AppendLine(".badge-success { background: #28a745; color: white; }");
            sb.AppendLine(".badge-danger { background: #dc3545; color: white; }");
            sb.AppendLine(".badge-warning { background: #ffc107; }");
            sb.AppendLine(".text-center { text-align: center; }");
            sb.AppendLine(".text-right { text-align: right; }");
            sb.AppendLine(".descripcion { max-width: 150px; word-wrap: break-word; }");
            sb.AppendLine("</style></head><body>");

            sb.AppendLine("<h1>REPORTE DE INSUMOS Y MOVIMIENTOS</h1>");
            sb.AppendLine($"<p style='text-align:center; margin-bottom: 15px;'>Período: {model.FechaDesde?.ToString("dd/MM/yyyy")} - {model.FechaHasta?.ToString("dd/MM/yyyy")}</p>");

            // Estadísticas
            sb.AppendLine("<table><tr>");
            sb.AppendLine($"<td style='text-align:center; border: 1px solid #ddd; padding: 10px;'><b>{model.TotalMovimientos}</b><br>Movimientos</td>");
            sb.AppendLine($"<td style='text-align:center; border: 1px solid #ddd; padding: 10px;'><b>{model.TotalIngresos:N2}</b><br>Total Ingresos</td>");
            sb.AppendLine($"<td style='text-align:center; border: 1px solid #ddd; padding: 10px;'><b>{model.TotalSalidas:N2}</b><br>Total Salidas</td>");
            sb.AppendLine($"<td style='text-align:center; border: 1px solid #ddd; padding: 10px;'><b>{model.InsumosConStockBajo}</b><br>Alertas Stock</td>");
            sb.AppendLine("</tr></table>");

            // Alertas de stock bajo
            if (model.Insumos.Any(i => i.StockBajo))
            {
                sb.AppendLine("<h2>⚠️ ALERTAS: Insumos con Stock Bajo</h2>");
                sb.AppendLine("<table>");
                sb.AppendLine("<tr><th>Insumo</th><th>Unidad</th><th>Stock Actual</th><th>Stock Mínimo</th><th>Déficit</th></tr>");

                foreach (var insumo in model.Insumos.Where(i => i.StockBajo).OrderBy(i => i.StockActual))
                {
                    var deficit = insumo.StockMinimo - insumo.StockActual;
                    sb.AppendLine("<tr style='background: #fff3cd;'>");
                    sb.AppendLine($"<td><b>{insumo.Nombre}</b></td>");
                    sb.AppendLine($"<td class='text-center'>{insumo.UnidadMedida}</td>");
                    sb.AppendLine($"<td class='text-center' style='color: #dc3545;'><b>{insumo.StockActual:N2}</b></td>");
                    sb.AppendLine($"<td class='text-center'>{insumo.StockMinimo:N2}</td>");
                    sb.AppendLine($"<td class='text-center' style='color: #dc3545;'><b>-{deficit:N2}</b></td>");
                    sb.AppendLine("</tr>");
                }

                sb.AppendLine("</table>");
            }

            // Tabla de movimientos con DESCRIPCIÓN
            var movimientosParaPdf = model.Movimientos.Take(50).ToList();
            sb.AppendLine($"<h2>Detalle de Movimientos (Últimos {movimientosParaPdf.Count})</h2>");
            sb.AppendLine("<table>");
            sb.AppendLine("<tr><th>ID</th><th>Fecha</th><th>Tipo</th><th>Insumo</th><th>Empleado</th><th>Cant.</th><th>P.Unit.</th><th>Total</th><th>Descripción</th></tr>");

            foreach (var m in movimientosParaPdf)
            {
                string badgeClass = m.TipoMovimiento == "Ingreso" ? "badge-success" : "badge-danger";

                sb.AppendLine("<tr>");
                sb.AppendLine($"<td class='text-center'>#{m.IdMovimiento}</td>");
                sb.AppendLine($"<td>{m.FechaMovimiento:dd/MM/yyyy HH:mm}</td>");
                sb.AppendLine($"<td class='text-center'><span class='badge {badgeClass}'>{m.TipoMovimiento}</span></td>");
                sb.AppendLine($"<td>{m.Insumo} <small>({m.UnidadMedida})</small></td>");
                sb.AppendLine($"<td>{m.Empleado}</td>");
                sb.AppendLine($"<td class='text-center'><b>{m.Cantidad:N2}</b></td>");
                sb.AppendLine($"<td class='text-right'>{(m.PrecioUnitario.HasValue ? $"Bs. {m.PrecioUnitario.Value:N2}" : "-")}</td>");
                sb.AppendLine($"<td class='text-right'>{(m.Total.HasValue ? $"Bs. {m.Total.Value:N2}" : "-")}</td>");

                // ✅ DESCRIPCIÓN INCLUIDA
                string descripcionTexto = string.IsNullOrEmpty(m.Descripcion) || m.Descripcion == "Sin descripción"
                    ? "<i>-</i>"
                    : m.Descripcion;
                sb.AppendLine($"<td class='descripcion'>{descripcionTexto}</td>");

                sb.AppendLine("</tr>");
            }

            sb.AppendLine("</table>");

            // Footer
            sb.AppendLine($"<p style='text-align:center; font-size:8px; margin-top:20px;'>Generado: {DateTime.Now:dd/MM/yyyy HH:mm}</p>");
            sb.AppendLine("</body></html>");

            return sb.ToString();
        }

    }
}