using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyectocatering.DAL.DBCONTEXT;
using Proyectocatering.Entity;
using System.Linq;
using System.Threading.Tasks;
using System;
using Proyectocatering.BLL.Interfaces;


namespace Proyectocatering.AplicacionWeb.Controllers
{
    public class BitacoraController : Controller
    {
        private readonly CateringMgContext _context;

        public BitacoraController(CateringMgContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string usuario = "", string modulo = "", string tipo = "", int page = 1)
        {
            int pageSize = 10;

            var query = _context.Bitacoras
                .Include(b => b.IdUsuarioNavigation)
                    .ThenInclude(u => u.IdEmpleadoNavigation)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(usuario))
            {
                query = query.Where(b =>
                    b.IdUsuarioNavigation.NombreUsuario.Contains(usuario) ||
                    b.IdUsuarioNavigation.IdEmpleadoNavigation.NombreCompleto.Contains(usuario));
            }

            if (!string.IsNullOrWhiteSpace(modulo))
            {
                query = query.Where(b => b.ModuloAfectado == modulo);
            }

            if (!string.IsNullOrWhiteSpace(tipo))
            {
                query = query.Where(b => b.TipoMovimiento == tipo);
            }

            int totalRecords = await query.CountAsync();

            var bitacoras = await query
                .OrderByDescending(b => b.FechaHora)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(b => new BitacoraViewModel
                {
                    IdBitacora = b.IdBitacora,
                    IdUsuario = b.IdUsuario,
                    NombreUsuario = b.IdUsuarioNavigation.NombreUsuario,
                    NombreEmpleado = b.IdUsuarioNavigation.IdEmpleadoNavigation.NombreCompleto,
                    Accion = b.Accion,
                    FechaHora = b.FechaHora ?? DateTime.MinValue,
                    ModuloAfectado = b.ModuloAfectado ?? "",
                    Detalle = b.Detalle ?? "",
                    TipoMovimiento = b.TipoMovimiento ?? ""
                })
                .ToListAsync();

            ViewData["TotalRecords"] = totalRecords;
            ViewData["PageSize"] = pageSize;
            ViewData["CurrentPage"] = page;
            ViewData["UsuarioFiltro"] = usuario;
            ViewData["ModuloFiltro"] = modulo;
            ViewData["TipoFiltro"] = tipo;

            return View(bitacoras);
        }
    }

    public class BitacoraViewModel
    {
        public int IdBitacora { get; set; }
        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; } = "";
        public string NombreEmpleado { get; set; } = "";
        public string Accion { get; set; } = "";
        public DateTime FechaHora { get; set; }
        public string ModuloAfectado { get; set; } = "";
        public string Detalle { get; set; } = "";
        public string TipoMovimiento { get; set; } = "";
    }
}
