using System;
using System.Collections.Generic;
using System.Data;

namespace Proyectocatering.Entity;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public int IdEmpleado { get; set; }

    public string NombreUsuario { get; set; } = null!;

    public string Contraseña { get; set; } = null!;

    public bool? Estado { get; set; }

    public DateTime? FechaRegistro { get; set; }
    public string? Correo { get; set; }
    public string? Telefono { get; set; }
    public int IdRol { get; set; }
    public string? UrlFoto { get; set; }
    public string? NombreFoto { get; set; }



    public virtual ICollection<Bitacora> Bitacoras { get; set; } = new List<Bitacora>();

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;


    public virtual Rol IdRolNavigation { get; set; } = null!;

}
