using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Proyectocatering.AplicacionWeb.Models
{
    public class UsuarioViewModel
    {
        public int IdUsuario { get; set; }

        [Required(ErrorMessage = "Seleccione un empleado")]
        public int IdEmpleado { get; set; }

        [Required(ErrorMessage = "Ingrese un nombre de usuario")]
        [StringLength(50)]
        public string NombreUsuario { get; set; }

        [DataType(DataType.Password)]
        public string? Contraseña { get; set; }


        [EmailAddress(ErrorMessage = "Correo no válido")]
        public string? Correo { get; set; }

        [Phone(ErrorMessage = "Teléfono no válido")]
        public string? Telefono { get; set; }

        [Required(ErrorMessage = "Seleccione un rol")]
        public int IdRol { get; set; }

        public bool? Estado { get; set; } = true;

        public string? UrlFoto { get; set; }

        public string? NombreFoto { get; set; }

        public IFormFile? Foto { get; set; }
        public string? RolNombre { get; set; }
        public DateTime? FechaRegistro { get; set; }



        public List<SelectListItem>? ListaRoles { get; set; }
        public List<SelectListItem>? ListaEmpleados { get; set; }
    }
}
