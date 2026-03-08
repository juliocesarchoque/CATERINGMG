using Proyectocatering.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Proyectocatering.BLL.Interfaces
{
    public interface IRolService
    {
        Task<List<Rol>> ObtenerTodos();
        Task<Rol?> ObtenerPorId(int idRol);
        Task<bool> Crear(Rol rol);
        Task<bool> Editar(Rol rol);
        Task<bool> Eliminar(int idRol);
    }
}
