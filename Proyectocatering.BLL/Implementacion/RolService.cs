using Proyectocatering.BLL.Interfaces;
using Proyectocatering.DAL.DBCONTEXT;
using Proyectocatering.Entity;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Proyectocatering.BLL.Servicios
{
    public class RolService : IRolService
    {
        private readonly CateringMgContext _context;

        public RolService(CateringMgContext context)
        {
            _context = context;
        }

        public async Task<List<Rol>> ObtenerTodos()
        {
            return await _context.Rols.ToListAsync();
        }

        public async Task<Rol?> ObtenerPorId(int idRol)
        {
            return await _context.Rols.FindAsync(idRol);
        }

        public async Task<bool> Crear(Rol rol)
        {
            _context.Rols.Add(rol);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> Editar(Rol rol)
        {
            _context.Rols.Update(rol);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> Eliminar(int idRol)
        {
            var rol = await _context.Rols.FindAsync(idRol);
            if (rol != null)
            {
                _context.Rols.Remove(rol);
                return await _context.SaveChangesAsync() > 0;
            }
            return false;
        }
    }
}
