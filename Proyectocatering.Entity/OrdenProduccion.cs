using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyectocatering.Entity
{
    [Table("OrdenProduccion")]
    public class OrdenProduccion
    {
        // ⬇️ AGREGAR CONSTRUCTOR
        public OrdenProduccion()
        {
        }

        [Key]
        public int IdOrdenProduccion { get; set; }

        [Required]
        public int IdDetallePedido { get; set; }

        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }

        [Required]
        [MaxLength(60)]
        public string Estado { get; set; } = "Pendiente";

        [MaxLength(40)]
        public string? Prioridad { get; set; }

        [MaxLength(1000)]
        public string? Observaciones { get; set; }

        // Navigation properties
        [ForeignKey("IdDetallePedido")]
        public virtual DetallePedido? DetallePedido { get; set; }

        // ⬇️ AGREGAR ESTA PROPIEDAD
    }
}