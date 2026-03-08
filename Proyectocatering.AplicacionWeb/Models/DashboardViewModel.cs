namespace Proyectocatering.AplicacionWeb.Models
{
    public class DashboardViewModel
    {
        // Estadísticas principales
        public decimal IngresosMesActual { get; set; }
        public decimal IngresosAnuales { get; set; }
        public int PedidosMes { get; set; }
        public int InsumosStockBajo { get; set; }

        // Totales financieros
        public decimal TotalPagosCompletados { get; set; }
        public decimal TotalPagosPendientes { get; set; }

        // Datos para gráficos
        public Dictionary<string, decimal> IngresosPorMes { get; set; } = new Dictionary<string, decimal>();
        public Dictionary<string, decimal> IngresosPorTipoPago { get; set; } = new Dictionary<string, decimal>();
        public Dictionary<string, int> PedidosPorEstado { get; set; } = new Dictionary<string, int>();
    }
}