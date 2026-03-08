using Proyectocatering.Entity;

namespace Proyectocatering.BLL.Interfaces
{
    public interface IEmpleadoService
    {
        Task<List<Empleado>> ObtenerTodos();
        Task<Empleado?> ObtenerPorId(int id);
        Task<bool> Crear(Empleado empleado);
        Task<bool> Editar(Empleado empleado);
        Task<bool> Eliminar(int id);
    }
}
