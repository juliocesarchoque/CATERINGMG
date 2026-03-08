using Proyectocatering.Entity;

public partial class Plato
{
    public int IdPlato { get; set; }
    public string Nombre { get; set; } = null!;
    public string? Descripcion { get; set; }
    public string? ImagenUrl { get; set; }
    public decimal Precio { get; set; }
    public bool? Activo { get; set; }
    public int? IdTipoPlato { get; set; }

    // Propiedad de navegación correcta para TipoPlato
    public virtual TipoPlato? IdTipoPlatoNavigation { get; set; }
    
    public virtual ICollection<Receta> Receta { get; set; } = new List<Receta>();
    public virtual ICollection<DetallePedido> DetallePedidos { get; set; } = new List<DetallePedido>();

}
