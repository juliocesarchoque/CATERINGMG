using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Proyectocatering.AplicacionWeb.Models
{
    public class InsumoViewModel
    {
        public int IdInsumo { get; set; }

        [Required(ErrorMessage = "Debe ingresar el nombre.")]
        public string Nombre { get; set; }

        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "Debe seleccionar la unidad de medida.")]
        public string UnidadMedida { get; set; }

        public decimal? StockMinimo { get; set; }
        public decimal? StockActual { get; set; }
        public bool Activo { get; set; }

        public List<SelectListItem> UnidadesMedida { get; set; } = new()
        {
            new SelectListItem("Kilogramos (kg)", "kg"),
            new SelectListItem("Gramos (g)", "g"),
            new SelectListItem("Litros (l)", "l"),
            new SelectListItem("Mililitros (ml)", "ml"),
            new SelectListItem("Unidades (u)", "u"),
            new SelectListItem("Paquetes (pqt)", "pqt"),
        };
    }
}
