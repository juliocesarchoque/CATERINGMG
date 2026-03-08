// BLL/Servicios/BitacoraService.cs
using Proyectocatering.BLL.Interfaces;
using Proyectocatering.DAL.DBCONTEXT;
using Proyectocatering.Entity;
using System;
using System.Threading.Tasks;

namespace Proyectocatering.BLL.Servicios
{
    public class BitacoraService : IBitacoraService
    {
        private readonly CateringMgContext _context;

        public BitacoraService(CateringMgContext context)
        {
            _context = context;
        }

        public async Task RegistrarMovimiento(int idUsuario, string accion, string modulo,
                                             string detalle, string tipoMovimiento,
                                             string descripcion = "", string direccionIp = "")
        {
            try
            {
                var bitacora = new Bitacora
                {
                    IdUsuario = idUsuario,
                    Accion = accion,
                    FechaHora = DateTime.Now,
                    ModuloAfectado = modulo,
                    TipoMovimiento = tipoMovimiento,
                    Detalle = detalle,
                    Descripcion = descripcion ?? "",
                    DireccionIp = direccionIp ?? ""
                };

                _context.Bitacoras.Add(bitacora);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al registrar bitácora: {ex.Message}", ex);
            }
        }
    }
}