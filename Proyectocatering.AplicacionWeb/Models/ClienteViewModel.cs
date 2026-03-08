namespace Proyectocatering.AplicacionWeb.Models
{
    public class ClienteViewModel
    {
        public int IdCliente { get; set; }
        public string NombreCompleto { get; set; } = null!;
        public string? Telefono { get; set; }
        public string? Correo { get; set; }
        public string TipoCliente { get; set; } = null!;
        public bool? Estado { get; set; }
        public string EstadoTexto => Estado == true ? "Activo" : "Inactivo";
    }
}
