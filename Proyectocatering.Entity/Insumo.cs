using System;
using System.Collections.Generic;

namespace Proyectocatering.Entity
{
    public partial class Insumo
    {
        // ⬇️ AGREGAR/MODIFICAR CONSTRUCTOR
        public Insumo()
        {
            RecetaInsumos = new List<RecetaInsumo>();
        }

        public int IdInsumo { get; set; }
        public string Nombre { get; set; } = null!;
        public string? Descripcion { get; set; }
        public string UnidadMedida { get; set; } = null!;
        public decimal? StockMinimo { get; set; }
        public decimal? StockActual { get; set; }
        public bool? Activo { get; set; }

        public virtual ICollection<RecetaInsumo> RecetaInsumos { get; set; } = new List<RecetaInsumo>();

        // ⬇️ AGREGAR ESTA PROPIEDAD
    }
}