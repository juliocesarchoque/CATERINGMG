using System;
using System.Collections.Generic;

namespace Proyectocatering.Entity
{
    public partial class Rol
    {
        public int IdRol { get; set; }

        public string NombreRol { get; set; } = null!;

        public string? Descripcion { get; set; }

        public string? Permisos { get; set; }

        public virtual ICollection<Empleado> Empleados { get; set; } = new List<Empleado>();

        // Agregar esta propiedad para la relación con Usuario
        public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
    }
}
