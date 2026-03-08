using Microsoft.EntityFrameworkCore;
using Proyectocatering.BLL.Interfaces;
using Proyectocatering.DAL.DBCONTEXT;
using Proyectocatering.Entity;

namespace Proyectocatering.BLL.Servicios
{
    public class EmpleadoService : IEmpleadoService
    {
        private readonly CateringMgContext _context;

        public EmpleadoService(CateringMgContext context)
        {
            _context = context;
        }

        public async Task<List<Empleado>> ObtenerTodos()
        {
            return await _context.Empleados.Include(e => e.IdRolNavigation).ToListAsync();
        }

        public async Task<Empleado?> ObtenerPorId(int id)
        {
            return await _context.Empleados.FindAsync(id);
        }

        public async Task<bool> Crear(Empleado empleado)
        {
            _context.Empleados.Add(empleado);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> Editar(Empleado empleado)
        {
            _context.Empleados.Update(empleado);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> Eliminar(int id)
        {
            var emp = await _context.Empleados.FindAsync(id);
            if (emp != null)
            {
                _context.Empleados.Remove(emp);
                return await _context.SaveChangesAsync() > 0;
            }
            return false;
        }
    }
}
