using System;
using System.Collections.Generic;

namespace Proyectocatering.Entity;

public partial class Empleado
{
    public int IdEmpleado { get; set; }

    public string NombreCompleto { get; set; } = null!;

    public string Cargo { get; set; } = null!;

    public string? Telefono { get; set; }

    public string? Correo { get; set; }

    public bool? Estado { get; set; }

    public int IdRol { get; set; }

    public virtual Rol IdRolNavigation { get; set; } = null!;


    public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
