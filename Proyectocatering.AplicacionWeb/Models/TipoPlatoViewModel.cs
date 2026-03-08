using System.ComponentModel.DataAnnotations;

namespace Proyectocatering.AplicacionWeb.Models
{
    public class TipoPlatoViewModel
    {
        public int IdTipoPlato { get; set; }

        [Required(ErrorMessage = "El nombre del tipo de plato es requerido")]
        [StringLength(100, MinimumLength = 3,
            ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres")]
        [Display(Name = "Nombre del Tipo de Plato")]
        public string Nombre { get; set; } = "";
    }
}