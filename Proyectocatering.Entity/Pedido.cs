using System;
using System.Collections.Generic;

namespace Proyectocatering.Entity;

public partial class Pedido
{
    public int IdPedido { get; set; }

    public int IdCliente { get; set; }

    public DateTime FechaEvento { get; set; }

    public string Estado { get; set; } = null!;
    
    public string? Observaciones { get; set; }

    public string? UbicacionEvento { get; set; }
    public decimal Total { get; set; } 

    public virtual Cliente IdClienteNavigation { get; set; } = null!;


    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();
    public virtual ICollection<DetallePedido> DetallePedidos { get; set; }

}
