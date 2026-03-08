using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Proyectocatering.AplicacionWeb.Models.ViewModels;
using Proyectocatering.BLL.Interfaces;
using Proyectocatering.Entity;

namespace Proyectocatering.AplicacionWeb.Controllers
{
    public class EmpleadoController : Controller
    {
        private readonly IEmpleadoService _empleadoService;
        private readonly IRolService _rolService;

        public EmpleadoController(IEmpleadoService empleadoService, IRolService rolService)
        {
            _empleadoService = empleadoService;
            _rolService = rolService;
        }

        // GET: /Empleado
        public async Task<IActionResult> Index()
        {
            var lista = await _empleadoService.ObtenerTodos();
            return View(lista);
        }

        // GET: /Empleado/Registrar
        [HttpGet]
        public async Task<IActionResult> Registrar()
        {
            var vm = new EmpleadoViewModel
            {
                Roles = await ObtenerSelectListRoles()
            };

            return View(vm);
        }

        // POST: /Empleado/Registrar
        [HttpPost]
        public async Task<IActionResult> Registrar(EmpleadoViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Roles = await ObtenerSelectListRoles();
                return View(vm);
            }

            var empleado = new Empleado
            {
                NombreCompleto = vm.NombreCompleto,
                Cargo = vm.Cargo,
                Telefono = vm.Telefono,
                Correo = vm.Correo,
                Estado = vm.Estado,
                IdRol = vm.IdRol
            };

            await _empleadoService.Crear(empleado);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Empleado/Editar/{id}
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var empleado = await _empleadoService.ObtenerPorId(id);
            if (empleado == null) return NotFound();

            var vm = new EmpleadoViewModel
            {
                IdEmpleado = empleado.IdEmpleado,
                NombreCompleto = empleado.NombreCompleto,
                Cargo = empleado.Cargo,
                Telefono = empleado.Telefono,
                Correo = empleado.Correo,
                Estado = empleado.Estado ?? true,
                IdRol = empleado.IdRol,
                Roles = await ObtenerSelectListRoles()
            };

            return View(vm);
        }

        // POST: /Empleado/Editar
        [HttpPost]
        public async Task<IActionResult> Editar(EmpleadoViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Roles = await ObtenerSelectListRoles();
                return View(vm);
            }

            var empleado = new Empleado
            {
                IdEmpleado = vm.IdEmpleado,
                NombreCompleto = vm.NombreCompleto,
                Cargo = vm.Cargo,
                Telefono = vm.Telefono,
                Correo = vm.Correo,
                Estado = vm.Estado,
                IdRol = vm.IdRol
            };

            await _empleadoService.Editar(empleado);
            return RedirectToAction(nameof(Index));
        }

        // Método privado reutilizable para roles
        private async Task<List<SelectListItem>> ObtenerSelectListRoles()
        {
            var roles = await _rolService.ObtenerTodos();
            return roles.Select(r => new SelectListItem
            {
                Value = r.IdRol.ToString(),
                Text = r.NombreRol
            }).ToList();
        }
    }
}
