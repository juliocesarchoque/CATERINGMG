using Proyectocatering.Entity;

public partial class Pago
{
    public int IdPago { get; set; }
    public int IdPedido { get; set; }
    public decimal Monto { get; set; }
    public DateTime? FechaPago { get; set; }
    public int? IdTipoPago { get; set; }   
    public string Estado { get; set; } = null!;
    public virtual Pedido IdPedidoNavigation { get; set; } = null!;
    public virtual TipoPago? IdTipoPagoNavigation { get; set; }
}
