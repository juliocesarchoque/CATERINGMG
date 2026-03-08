using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Proyectocatering.AplicacionWeb.Models
{
    /// <summary>
    /// ViewModel para registrar consumo de insumos en una orden de producción
    /// </summary>
    public class ConsumoInsumoViewModel
    {
        public int IdOrdenProduccion { get; set; }

        [Display(Name = "Número de Pedido")]
        public int NumeroPedido { get; set; }

        [Display(Name = "Plato")]
        public string PlatoNombre { get; set; }

        [Display(Name = "Cantidad del Pedido")]
        public int CantidadPedido { get; set; }

        [Display(Name = "Estado")]
        public string Estado { get; set; }

        // Lista de insumos según la receta
        public List<InsumoRecetaItem> InsumosReceta { get; set; } = new List<InsumoRecetaItem>();

        // Para consumo manual (cuando no hay receta)
        [Display(Name = "Insumo")]
        public int? IdInsumoManual { get; set; }

        [Display(Name = "Cantidad a Consumir")]
        public decimal? CantidadManual { get; set; }

        public List<SelectListItem> InsumosDisponibles { get; set; } = new List<SelectListItem>();

        // Consumos ya registrados
        public List<ConsumoRegistradoItem> ConsumosRegistrados { get; set; } = new List<ConsumoRegistradoItem>();
    }

    /// <summary>
    /// Item de insumo según la receta
    /// </summary>
    public class InsumoRecetaItem
    {
        public int IdInsumo { get; set; }

        [Display(Name = "Insumo")]
        public string NombreInsumo { get; set; }

        [Display(Name = "Cantidad por Plato")]
        public decimal CantidadPorPlato { get; set; }

        [Display(Name = "Cantidad Necesaria")]
        public decimal CantidadNecesaria { get; set; }

        [Display(Name = "Unidad")]
        public string UnidadMedida { get; set; }

        [Display(Name = "Stock Actual")]
        public decimal StockActual { get; set; }

        [Display(Name = "Cantidad a Consumir")]
        [Range(0, double.MaxValue, ErrorMessage = "La cantidad debe ser mayor o igual a 0")]
        public decimal CantidadAConsumir { get; set; }
    }

    /// <summary>
    /// Item de consumo ya registrado
    /// </summary>
    public class ConsumoRegistradoItem
    {
        public int IdConsumo { get; set; }
        public string NombreInsumo { get; set; }
        public decimal CantidadConsumida { get; set; }
        public string UnidadMedida { get; set; }
        public DateTime FechaConsumo { get; set; }
    }
}