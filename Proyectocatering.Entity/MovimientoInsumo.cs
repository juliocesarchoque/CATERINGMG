using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyectocatering.Entity
{
    [Table("MovimientoInsumo")]
    public partial class MovimientoInsumo
    {
        [Key]
        public int IdMovimiento { get; set; }

        [Required]
        public DateTime FechaMovimiento { get; set; } = DateTime.Now;

        [Required]
        [StringLength(10)]
        public string TipoMovimiento { get; set; } // "Ingreso" o "Salida"

        [StringLength(400)]
        public string Descripcion { get; set; }

        [Required]
        public int IdEmpleado { get; set; }

        [Required]
        public int IdInsumo { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Cantidad { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? PrecioUnitario { get; set; }

        // ✅ PROPIEDAD AGREGADA - Vincular con Orden de Producción (opcional)
        public int? IdOrdenProduccion { get; set; }

        // Navegación
        [ForeignKey("IdEmpleado")]
        public virtual Empleado IdEmpleadoNavigation { get; set; }

        [ForeignKey("IdInsumo")]
        public virtual Insumo IdInsumoNavigation { get; set; }

        [ForeignKey("IdOrdenProduccion")]
        public virtual OrdenProduccion IdOrdenProduccionNavigation { get; set; }
    }
}