// BLL/Interfaces/IBitacoraService.cs
using System.Threading.Tasks;

namespace Proyectocatering.BLL.Interfaces
{
    public interface IBitacoraService
    {
        Task RegistrarMovimiento(int idUsuario, string accion, string modulo,
                                string detalle, string tipoMovimiento,
                                string descripcion = "", string direccionIp = "");
    }
}