using System;
using System.Collections.Generic;

namespace Proyectocatering.Entity;

public partial class TipoPlato
{
    public int IdTipoPlato { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Plato> Platos { get; set; } = new List<Plato>();
}
