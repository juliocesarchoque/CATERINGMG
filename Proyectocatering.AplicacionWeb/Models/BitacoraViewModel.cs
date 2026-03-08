namespace Proyectocatering.AplicacionWeb.Models
{
    public class BitacoraViewModel
    {
        public int IdBitacora { get; set; }
        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; } = "";
        public string NombreEmpleado { get; set; } = "";
        public string Accion { get; set; } = "";
        public DateTime FechaHora { get; set; }
        public string ModuloAfectado { get; set; } = "";
        public string Detalle { get; set; } = "";
        public string TipoMovimiento { get; set; } = "";
    }

}
