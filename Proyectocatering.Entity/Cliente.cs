using System;
using System.Collections.Generic;

namespace Proyectocatering.Entity;

public partial class Cliente
{
    public int IdCliente { get; set; }

    public string NombreCompleto { get; set; } = null!;

    public string? Telefono { get; set; }

    public string? Correo { get; set; }

    public string TipoCliente { get; set; } = null!;

    public bool? Estado { get; set; }

    public virtual ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}
