using Proyectocatering.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Proyectocatering.BLL.Interfaces
{
    public interface IUsuarioService
    {
        // Usuarios
        Task<List<Usuario>> ObtenerTodos();
        Task<Usuario> ObtenerPorId(int id);
        Task CrearUsuario(Usuario usuario);
        Task Actualizar(Usuario usuario);
        Task Eliminar(int id);

        // Roles
        Task<List<Rol>> ObtenerRoles();

        // Empleados
        Task<List<Empleado>> ObtenerEmpleados();
    }
}
