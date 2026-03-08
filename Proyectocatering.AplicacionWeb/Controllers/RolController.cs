using Microsoft.AspNetCore.Mvc;
using Proyectocatering.BLL.Interfaces;
using Proyectocatering.Entity;
using System.Threading.Tasks;

namespace Proyectocatering.AplicacionWeb.Controllers
{
    public class RolController : Controller
    {
        private readonly IRolService _rolService;

        public RolController(IRolService rolService)
        {
            _rolService = rolService;
        }

        public async Task<IActionResult> Index()
        {
            var lista = await _rolService.ObtenerTodos();
            return View(lista);
        }

        [HttpGet]
        public IActionResult Registrar()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Registrar(Rol rol, List<string> PermisosSeleccionados)
        {
            if (!ModelState.IsValid)
                return View(rol);
                
            rol.Permisos = PermisosSeleccionados != null ? string.Join(",", PermisosSeleccionados) : "";

            await _rolService.Crear(rol);
            return RedirectToAction("Index");
        }


        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {   
            var rol = await _rolService.ObtenerPorId(id);
            if (rol == null) return NotFound();
            return View(rol);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Rol rol, List<string> PermisosSeleccionados)
        {
            if (!ModelState.IsValid)
                return View(rol);

            rol.Permisos = PermisosSeleccionados != null ? string.Join(",", PermisosSeleccionados) : "";

            await _rolService.Editar(rol);
            return RedirectToAction("Index");
        }


        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            await _rolService.Eliminar(id);
            return RedirectToAction("Index");
        }
    }
}
