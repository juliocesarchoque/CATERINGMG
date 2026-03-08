using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Proyectocatering.AplicacionWeb.Models
{
    public class DetallePedidoItemViewModel
    {
        public int IdDetallePedido { get; set; }
        public int IdPlato { get; set; }
        public string PlatoNombre { get; set; }
        public int Cantidad { get; set; }
        public bool Selected { get; set; } = false;
    }

    public class OrdenProduccionViewModel
    {
        public int IdPedido { get; set; }
        [Display(Name = "Nombre del Cliente o Número de Pedido")]
        public string PedidoBusqueda { get; set; }
        public List<DetallePedidoItemViewModel> Detalles { get; set; } = new();
        [DataType(DataType.Date)]
        public DateTime FechaInicio { get; set; }
        [DataType(DataType.Date)]
        public DateTime? FechaFin { get; set; }
        public string Estado { get; set; } = "Pendiente";
        public string Prioridad { get; set; }
        public string Observaciones { get; set; }
        public List<SelectListItem> ListaPedidos { get; set; } = new();
        public List<SelectListItem> ListaEmpleados { get; set; } = new();
        public List<int> IdsEmpleadosAsignados { get; set; } = new();
    }

    public class OrdenProduccionListarViewModel
    {
        public int IdOrdenProduccion { get; set; }
        public string NombreCliente { get; set; }
        public int NumeroPedido { get; set; }
        public List<string> Platos { get; set; }
        public List<int> Cantidades { get; set; }
        [DataType(DataType.Date)]
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public string Estado { get; set; }
        public string Prioridad { get; set; }
    }

    public class DetallePedidoViewModel
    {
        public int IdDetallePedido { get; set; }
        public int IdPlato { get; set; }
        public string PlatoNombre { get; set; }
        public int Cantidad { get; set; }
        public bool Selected { get; set; }
    }

    // ✅ CLASE ACTUALIZADA CON ConsumosRegistrados
    public class OrdenProduccionDetalleViewModel
    {
        public int IdOrdenProduccion { get; set; }
        public int NumeroPedido { get; set; }
        public string NombreCliente { get; set; }
        public string PlatoNombre { get; set; }
        public int Cantidad { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public string Estado { get; set; }
        public string Prioridad { get; set; }
        public string Observaciones { get; set; }

        // ✅ NUEVA PROPIEDAD AGREGADA
        public List<ConsumoRegistradoDto> ConsumosRegistrados { get; set; } = new List<ConsumoRegistradoDto>();
    }

    public class OrdenProduccionEditarViewModel
    {
        public int IdOrdenProduccion { get; set; }

        [Display(Name = "Número de Pedido")]
        public int NumeroPedido { get; set; }

        [Display(Name = "Cliente")]
        public string NombreCliente { get; set; }

        [Display(Name = "Plato")]
        public string PlatoNombre { get; set; }

        [Display(Name = "Cantidad")]
        public int Cantidad { get; set; }

        [Required(ErrorMessage = "La fecha de inicio es requerida")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de Inicio")]
        public DateTime FechaInicio { get; set; }

        [Required(ErrorMessage = "La fecha de fin es requerida")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de Fin")]
        public DateTime FechaFin { get; set; }

        [Required(ErrorMessage = "El estado es requerido")]
        [StringLength(50)]
        [Display(Name = "Estado")]
        public string Estado { get; set; } = "Pendiente";

        [StringLength(100)]
        [Display(Name = "Prioridad")]
        public string Prioridad { get; set; } = "Normal";

        [StringLength(500)]
        [Display(Name = "Observaciones")]
        public string Observaciones { get; set; }

        // ✅ CONSTANTES PARA LAS CATEGORÍAS
        public static readonly string[] EstadosDisponibles = { "Pendiente", "En Progreso", "Completada", "Cancelada" };
        public static readonly string[] PrioridadesDisponibles = { "Baja", "Normal", "Alta" };
    }

    // ✅ DTO para los consumos registrados
    public class ConsumoRegistradoDto
    {
        public string NombreInsumo { get; set; }
        public decimal CantidadConsumida { get; set; }
        public string UnidadMedida { get; set; }
        public DateTime FechaConsumo { get; set; }
        public decimal StockRestante { get; set; }
        public decimal StockMinimo { get; set; }
    }
}