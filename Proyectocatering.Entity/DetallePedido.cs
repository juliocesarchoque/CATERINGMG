using System.ComponentModel.DataAnnotations.Schema;

namespace Proyectocatering.Entity
{
    public class DetallePedido
    {
        public int IdDetallePedido { get; set; }

        public int IdPedido { get; set; }
        public Pedido Pedido { get; set; }

        public int IdPlato { get; set; }
        public Plato Plato { get; set; } 
        
        public int Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }

        [NotMapped]
        public decimal SubTotal => Cantidad * PrecioUnitario;
        public virtual ICollection<OrdenProduccion> OrdenProduccions { get; set; } = new List<OrdenProduccion>();

    }

}
