using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace Proyectocatering.AplicacionWeb.Models
{
    public class RecetaViewModel
    {
        public int IdReceta { get; set; }

        [Required]
        [Display(Name = "Plato")]
        public int IdPlato { get; set; }

        [StringLength(1000)]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        [Display(Name = "Tiempo de Preparación (min)")]
        public int? TiempoPreparacion { get; set; }

        [Display(Name = "Instrucciones")]
        public string? Instrucciones { get; set; }

        [Display(Name = "Costo Estimado (Bs.)")]
        [DataType(DataType.Currency)]
        public decimal? CostoEstimado { get; set; }

        // Para cargar el dropdown de platos
        public IEnumerable<SelectListItem>? ListaPlatos { get; set; }
    }
}
