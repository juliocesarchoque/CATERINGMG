using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Proyectocatering.AplicacionWeb.Models
{
    // ========== REPORTE DE PEDIDOS ==========
    public class ReportePedidosViewModel
    {
        [Display(Name = "Fecha Desde")]
        [DataType(DataType.Date)]
        public DateTime? FechaDesde { get; set; }

        [Display(Name = "Fecha Hasta")]
        [DataType(DataType.Date)]
        public DateTime? FechaHasta { get; set; }

        [Display(Name = "Estado")]
        public string Estado { get; set; }

        [Display(Name = "Cliente")]
        public int? IdCliente { get; set; }

        // Resultados
        public List<PedidoReporteItem> Pedidos { get; set; } = new List<PedidoReporteItem>();

        // Estadísticas
        public int TotalPedidos { get; set; }
        public decimal TotalVentas { get; set; }
        public decimal PromedioVenta { get; set; }
        public Dictionary<string, int> PedidosPorEstado { get; set; } = new Dictionary<string, int>();
        public List<PlatoVendidoItem> PlatosMasVendidos { get; set; } = new List<PlatoVendidoItem>();

    }

    public class PedidoReporteItem
    {
        public int IdPedido { get; set; }
        public string Cliente { get; set; }
        public DateTime FechaEvento { get; set; }
        public string Estado { get; set; }
        public string UbicacionEvento { get; set; }
        public decimal Total { get; set; }
        public int CantidadPlatos { get; set; }
    }
    public class PlatoVendidoItem
    {
        public int IdPlato { get; set; }
        public string NombrePlato { get; set; }
        public int CantidadVendida { get; set; }
        public decimal TotalVentas { get; set; }
    }


    // ========== REPORTE FINANCIERO ==========
    public class ReporteFinancieroViewModel
    {
        [Display(Name = "Fecha Desde")]
        [DataType(DataType.Date)]
        public DateTime? FechaDesde { get; set; }

        [Display(Name = "Fecha Hasta")]
        [DataType(DataType.Date)]
        public DateTime? FechaHasta { get; set; }

        [Display(Name = "Tipo de Pago")]
        public int? IdTipoPago { get; set; }

        [Display(Name = "Estado")]
        public string Estado { get; set; }

        // Resultados
        public List<PagoReporteItem> Pagos { get; set; } = new List<PagoReporteItem>();

        // Estadísticas
        public decimal TotalIngresos { get; set; }
        public decimal TotalPendiente { get; set; }
        public int TotalPagos { get; set; }
        public Dictionary<string, decimal> IngresosPorTipoPago { get; set; } = new Dictionary<string, decimal>();
        public Dictionary<string, decimal> IngresosPorMes { get; set; } = new Dictionary<string, decimal>();
    }

    public class PagoReporteItem
    {
        public int IdPago { get; set; }
        public int IdPedido { get; set; }
        public string Cliente { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaPago { get; set; }
        public string TipoPago { get; set; }
        public string Estado { get; set; }
    }

    // ========== REPORTE DE INSUMOS ==========
    public class ReporteInsumosViewModel
    {
        [Display(Name = "Fecha Desde")]
        [DataType(DataType.Date)]
        public DateTime? FechaDesde { get; set; }

        [Display(Name = "Fecha Hasta")]
        [DataType(DataType.Date)]
        public DateTime? FechaHasta { get; set; }

        [Display(Name = "Tipo de Movimiento")]
        public string TipoMovimiento { get; set; }

        [Display(Name = "Insumo")]
        public int? IdInsumo { get; set; }

        // Listas de datos
        public List<MovimientoInsumoDto> Movimientos { get; set; } = new List<MovimientoInsumoDto>();
        public List<InsumoResumenDto> Insumos { get; set; } = new List<InsumoResumenDto>();

        // Estadísticas
        public int TotalMovimientos { get; set; }
        public decimal TotalIngresos { get; set; }
        public decimal TotalSalidas { get; set; }
        public int InsumosConStockBajo { get; set; }
    }
    /// <summary>
    /// DTO para los movimientos de insumos - INCLUYE DESCRIPCIÓN
    /// </summary>
    public class MovimientoInsumoDto
    {
        public int IdMovimiento { get; set; }

        [Display(Name = "Fecha")]
        public DateTime FechaMovimiento { get; set; }

        [Display(Name = "Tipo")]
        public string TipoMovimiento { get; set; }

        [Display(Name = "Insumo")]
        public string Insumo { get; set; }

        [Display(Name = "Unidad")]
        public string UnidadMedida { get; set; }

        [Display(Name = "Empleado")]
        public string Empleado { get; set; }

        [Display(Name = "Cantidad")]
        public decimal Cantidad { get; set; }

        [Display(Name = "Precio Unitario")]
        public decimal? PrecioUnitario { get; set; }

        [Display(Name = "Total")]
        public decimal? Total { get; set; }

        // ✅ CAMPO AGREGADO - DESCRIPCIÓN
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }
    }

    /// <summary>
    /// DTO para el resumen de insumos
    /// </summary>
    public class InsumoResumenDto
    {
        public int IdInsumo { get; set; }

        [Display(Name = "Insumo")]
        public string Nombre { get; set; }

        [Display(Name = "Unidad")]
        public string UnidadMedida { get; set; }

        [Display(Name = "Stock Actual")]
        public decimal StockActual { get; set; }

        [Display(Name = "Stock Mínimo")]
        public decimal StockMinimo { get; set; }

        [Display(Name = "Total Ingresos")]
        public decimal TotalIngresos { get; set; }

        [Display(Name = "Total Salidas")]
        public decimal TotalSalidas { get; set; }

        [Display(Name = "Stock Bajo")]
        public bool StockBajo { get; set; }
    }
}
public class InsumoReporteItem
    {
        public int IdInsumo { get; set; }
        public string Nombre { get; set; }
        public string UnidadMedida { get; set; }
        public decimal StockActual { get; set; }
        public decimal StockMinimo { get; set; }
        public bool StockBajo { get; set; }
        public decimal TotalIngresos { get; set; }
        public decimal TotalSalidas { get; set; }
    }

    public class MovimientoInsumoReporteItem
    {
        public int IdMovimiento { get; set; }
        public DateTime FechaMovimiento { get; set; }
        public string TipoMovimiento { get; set; }
        public string Insumo { get; set; }
        public string Empleado { get; set; }
        public decimal Cantidad { get; set; }
        public decimal? PrecioUnitario { get; set; }
        public decimal? Total { get; set; }
        public string Descripcion { get; set; }
    }
