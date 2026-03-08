// Entity/Bitacora.cs
using System;
using System.Collections.Generic;
namespace Proyectocatering.Entity;

public partial class Bitacora
{
    public int IdBitacora { get; set; }
    public int IdUsuario { get; set; }
    public string Accion { get; set; } = null!;
    public DateTime? FechaHora { get; set; }
    public string? ModuloAfectado { get; set; }
    public string? Detalle { get; set; }
    public string? TipoMovimiento { get; set; }
    public string? Descripcion { get; set; }
    public string? DireccionIp { get; set; }
    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}