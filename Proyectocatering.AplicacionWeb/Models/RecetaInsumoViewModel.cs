using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Proyectocatering.AplicacionWeb.Models
{
    public class RecetaInsumoViewModel
    {
        public int IdReceta { get; set; }

        [BindNever]
        [ValidateNever]
        public string NombreReceta { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un insumo")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un insumo válido")]
        public int IdInsumo { get; set; }

        [Required(ErrorMessage = "Debe ingresar la cantidad")]
        [Range(0.01, double.MaxValue, ErrorMessage = "La cantidad debe ser mayor a cero")]
        public decimal Cantidad { get; set; }

        [BindNever]
        [ValidateNever]
        public List<SelectListItem> ListaInsumos { get; set; }

        [BindNever]
        [ValidateNever]
        public List<InsumoAsignadoDto> InsumosAsignados { get; set; }
    }

    public class InsumoAsignadoDto
    {
        public int IdRecetaInsumo { get; set; }
        public int IdInsumo { get; set; }
        public string NombreInsumo { get; set; }
        public decimal Cantidad { get; set; }
        public string UnidadMedida { get; set; }
    }
}
