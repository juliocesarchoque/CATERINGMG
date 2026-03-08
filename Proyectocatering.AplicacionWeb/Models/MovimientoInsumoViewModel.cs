using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System;

namespace Proyectocatering.AplicacionWeb.Models
{
    // Este ViewModel maneja el registro de INGRESOS, SALIDAS, MERMAS y CONSUMOS NO VINCULADOS a OP.
    public class MovimientoInsumoViewModel
    {
        // Propiedades de la Entidad MovimientoInsumo
        public int IdMovimiento { get; set; }

        [Display(Name = "Tipo de Movimiento")]
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        public string TipoMovimiento { get; set; }

        [Display(Name = "Descripción (Motivo)")]
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [StringLength(400)]
        public string Descripcion { get; set; }

        public int IdEmpleado { get; set; } // Puede ser seteado por el controlador con el usuario logueado.

        [Display(Name = "Insumo")]
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        public int IdInsumo { get; set; }

        [Display(Name = "Cantidad")]
        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "La {0} debe ser mayor a cero.")]
        public decimal Cantidad { get; set; }

        [Display(Name = "Precio Unitario (Ingreso)")]
        [DisplayFormat(DataFormatString = "{0:N2}")]
        public decimal? PrecioUnitario { get; set; } // Solo obligatorio para Ingresos

        public int? IdOrdenProduccion { get; set; } // Opcional, para consumos directos o ajustes (NULL)

        // Propiedades auxiliares para la vista
        public string InsumoNombre { get; set; } // Para mostrar en la vista
        public string EmpleadoNombre { get; set; } // Para mostrar en la vista

        public IEnumerable<SelectListItem> TiposMovimiento { get; set; }
        public IEnumerable<SelectListItem> Insumos { get; set; }
        public IEnumerable<SelectListItem> Empleados { get; set; }
    }
}