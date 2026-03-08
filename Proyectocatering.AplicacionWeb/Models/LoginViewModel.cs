using System.ComponentModel.DataAnnotations;

namespace Proyectocatering.AplicacionWeb.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Ingrese el nombre de usuario")]
        public string NombreUsuario { get; set; }

        [Required(ErrorMessage = "Ingrese la contraseña")]
        [DataType(DataType.Password)]
        public string Contraseña { get; set; }

        public bool Recordarme { get; set; }
    }
}
