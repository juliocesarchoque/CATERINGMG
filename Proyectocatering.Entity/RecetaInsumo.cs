using System;
using System.Collections.Generic;

namespace Proyectocatering.Entity;

public partial class RecetaInsumo
{
    public int IdRecetaInsumo { get; set; }

    public int IdReceta { get; set; }

    public int IdInsumo { get; set; }

    public decimal Cantidad { get; set; }

    public virtual Insumo IdInsumoNavigation { get; set; } = null!;

    public virtual Receta IdRecetaNavigation { get; set; } = null!;
}
