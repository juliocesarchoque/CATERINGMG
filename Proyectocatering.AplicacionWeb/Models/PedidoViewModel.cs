// Models/PedidoViewModel.cs
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Proyectocatering.AplicacionWeb.Models
{
    public class PedidoViewModel
    {
        public int IdPedido { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un cliente")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un cliente válido")]
        [Display(Name = "Cliente")]
        public int IdCliente { get; set; }

        [Display(Name = "Nombre del Cliente")]
        public string NombreCliente { get; set; } = "";

        [Required(ErrorMessage = "La fecha del evento es requerida")]
        [Display(Name = "Fecha del Evento")]
        [DataType(DataType.Date)]
        public DateTime FechaEvento { get; set; } = DateTime.Now;

        [Display(Name = "Ubicación del Evento")]
        [StringLength(200)]
        public string? UbicacionEvento { get; set; } // 👈 Nullable, sin Required

        [Required(ErrorMessage = "El estado es requerido")]
        [Display(Name = "Estado")]
        public string Estado { get; set; } = "Pendiente";

        [Display(Name = "Observaciones")]
        [StringLength(500)]
        public string? Observaciones { get; set; } // 👈 Nullable, sin Required

        [Required(ErrorMessage = "El total es requerido")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El total debe ser mayor a 0")]
        [Display(Name = "Costo Total del Pedido")]
        public decimal Total { get; set; } = 0;

        [Display(Name = "Total Pagado")]
        public decimal TotalPagado { get; set; } = 0;

        // Propiedades calculadas
        public decimal SaldoPendiente => Total - TotalPagado;
        public decimal PorcentajePagado => Total > 0 ? (TotalPagado / Total) * 100 : 0;
        public bool EstaPagadoCompletamente => TotalPagado >= Total;

        // Listas para dropdowns
        public List<SelectListItem> ListaClientes { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> ListaPlatos { get; set; } = new List<SelectListItem>();
        public Dictionary<int, decimal> PreciosPlatos { get; set; } = new Dictionary<int, decimal>();

        // Detalles del pedido
        public List<DetallePedidoItem> Detalles { get; set; } = new List<DetallePedidoItem>();
    }

    public class DetallePedidoItem
    {
        public int? IdDetallePedido { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un plato")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un plato válido")]
        [Display(Name = "Plato")]
        public int IdPlato { get; set; } = 0;

        [Required(ErrorMessage = "La cantidad es requerida")]
        [Range(1, 10000, ErrorMessage = "La cantidad debe ser al menos 1")]
        [Display(Name = "Cantidad")]
        public int Cantidad { get; set; } = 1;

        [Required(ErrorMessage = "El precio unitario es requerido")]
        [Range(0.01, 999999, ErrorMessage = "El precio debe ser mayor a 0")]
        [Display(Name = "Precio Unitario")]
        public decimal PrecioUnitario { get; set; } = 0;

        [Display(Name = "Nombre del Plato")]
        public string NombrePlato { get; set; } = "";

        // Propiedad calculada
        public decimal Subtotal => Cantidad * PrecioUnitario;
    }
}