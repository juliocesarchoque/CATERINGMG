using System;
using System.Collections.Generic;

namespace Proyectocatering.Entity;

public partial class Receta
{
    public int IdReceta { get; set; }

    public int IdPlato { get; set; }

    public string? Descripcion { get; set; }

    public int? TiempoPreparacion { get; set; }

    public string? Instrucciones { get; set; }

    public decimal? CostoEstimado { get; set; }

    public virtual Plato IdPlatoNavigation { get; set; } = null!;

    public virtual ICollection<RecetaInsumo> RecetaInsumos { get; set; } = new List<RecetaInsumo>();
}
