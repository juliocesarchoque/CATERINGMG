using Proyectocatering.BLL.Interfaces;
using Proyectocatering.DAL.DBCONTEXT;
using Proyectocatering.Entity;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace Proyectocatering.BLL.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly CateringMgContext _context;

        public UsuarioService(CateringMgContext context)
        {
            _context = context;
        }

        // Obtener todos los usuarios con sus relaciones
        public async Task<List<Usuario>> ObtenerTodos()
        {
            return await _context.Usuarios
                .Include(u => u.IdRolNavigation)
                .Include(u => u.IdEmpleadoNavigation)
                .ToListAsync();
        }

        // Obtener un usuario por su Id
        public async Task<Usuario> ObtenerPorId(int id)
        {
            return await _context.Usuarios
                .Include(u => u.IdRolNavigation)
                .Include(u => u.IdEmpleadoNavigation)
                .FirstOrDefaultAsync(u => u.IdUsuario == id);
        }

        // Crear un nuevo usuario
        public async Task CrearUsuario(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
        }

        // Actualizar un usuario
        public async Task Actualizar(Usuario usuario)
        {
            _context.Usuarios.Update(usuario);
            await _context.SaveChangesAsync();
        }

        // Eliminar un usuario
        public async Task Eliminar(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario != null)
            {
                _context.Usuarios.Remove(usuario);
                await _context.SaveChangesAsync();
            }
        }

        // Obtener lista de roles
        public async Task<List<Rol>> ObtenerRoles()
        {
            return await _context.Rols.ToListAsync(); // Asegúrate que sea `Rols`
        }

        // Obtener lista de empleados
        public async Task<List<Empleado>> ObtenerEmpleados()
        {
            return await _context.Empleados.ToListAsync();
        }
    }
}
