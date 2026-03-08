using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace Proyectocatering.AplicacionWeb.Models.ViewModels
{
    public class EmpleadoViewModel
    {
        public int IdEmpleado { get; set; }
        public string NombreCompleto { get; set; }
        public string Cargo { get; set; }
        public string? Telefono { get; set; }
        public string? Correo { get; set; }
        public bool Estado { get; set; } = true;
        public int IdRol { get; set; }
        public List<SelectListItem>? Roles { get; set; }

        public int IdUsuario { get; set; }
        public string Rol { get; set; }
    }
}
