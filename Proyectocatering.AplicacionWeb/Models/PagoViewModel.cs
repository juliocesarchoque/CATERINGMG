using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Proyectocatering.AplicacionWeb.Models
{
    public class PagoViewModel
    {
        public int IdPago { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un pedido.")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un pedido válido.")]
        public int IdPedido { get; set; }

        [BindNever]
        public string NombreCliente { get; set; } = "";


        [Required(ErrorMessage = "Debe ingresar un monto.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor a cero.")]
        public decimal Monto { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una fecha.")]
        [DataType(DataType.Date)]
        public DateTime FechaPago { get; set; } // Usa DateTime directamente si estás seguro que nunca será null

        [Required(ErrorMessage = "Debe seleccionar un tipo de pago.")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un tipo de pago válido.")]
        public int IdTipoPago { get; set; }

        [BindNever]
        public string NombreTipoPago { get; set; } = "";
        // NUEVO: Propiedad Estado
        [Required(ErrorMessage = "Debe seleccionar el estado del pago.")]
        public string Estado { get; set; }
        public decimal TotalPedido { get; set; }


        // NUEVO: Listas para Select
        public List<SelectListItem> ListaTipoPago { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> ListaPedidos { get; set; } = new List<SelectListItem>();
    }
}
