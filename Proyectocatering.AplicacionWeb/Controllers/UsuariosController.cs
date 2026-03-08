using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Proyectocatering.AplicacionWeb.Models;
using Proyectocatering.BLL.Interfaces;
using Proyectocatering.DAL.DBCONTEXT;
using Proyectocatering.Entity;
using System.Security.Claims;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Proyectocatering.AplicacionWeb.Controllers
{
    [Authorize]
    public class UsuariosController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly IUsuarioService _usuarioService;
        private readonly CateringMgContext _context;

        public UsuariosController(IWebHostEnvironment env, IUsuarioService usuarioService, CateringMgContext context)
        {
            _env = env;
            _usuarioService = usuarioService;
            _context = context;
        }

        // -------------------- LOGIN / LOGOUT --------------------
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var usuario = await _context.Usuarios
                .Include(u => u.IdRolNavigation)
                .Include(u => u.IdEmpleadoNavigation)
                .FirstOrDefaultAsync(u => u.NombreUsuario == model.NombreUsuario);

            if (usuario == null)
            {
                ModelState.AddModelError("", "Usuario o contraseña incorrectos");
                return View(model);
            }

            // Migrar contraseña a hash si es texto plano
            if (!usuario.Contraseña.StartsWith("$2"))
            {
                usuario.Contraseña = BCrypt.Net.BCrypt.HashPassword(usuario.Contraseña);
                await _context.SaveChangesAsync();
            }

            // Verificar contraseña
            if (!BCrypt.Net.BCrypt.Verify(model.Contraseña, usuario.Contraseña))
            {
                ModelState.AddModelError("", "Usuario o contraseña incorrectos");
                return View(model);
            }

            // ✅ VALIDAR QUE EL USUARIO TENGA UN EMPLEADO ASOCIADO
            if (usuario.IdEmpleadoNavigation == null)
            {
                ModelState.AddModelError("", "El usuario no tiene un empleado asociado. Contacte al administrador.");
                return View(model);
            }

            // ✅ CREAR CLAIMS CON EmpleadoId
            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
        new Claim("IdUsuario", usuario.IdUsuario.ToString()),
        new Claim(ClaimTypes.Name, usuario.NombreUsuario),
        new Claim(ClaimTypes.Role, usuario.IdRolNavigation.NombreRol),
        new Claim("EmpleadoId", usuario.IdEmpleadoNavigation.IdEmpleado.ToString()) // ✅ AGREGADO
    };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = model.Recordarme
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            return RedirectToAction("Index", "Home");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Usuarios");
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult AccesoDenegado()
        {
            return View();
        }

        // -------------------- INDEX --------------------
        [HttpGet]
        public async Task<IActionResult> Index(string filtroNombre, string filtrarRol, string filtrarEstado)
        {
            var usuarios = await _usuarioService.ObtenerTodos();

            if (!string.IsNullOrEmpty(filtroNombre))
                usuarios = usuarios.Where(u => u.NombreUsuario.Contains(filtroNombre, StringComparison.OrdinalIgnoreCase)).ToList();

            if (!string.IsNullOrEmpty(filtrarRol))
                usuarios = usuarios.Where(u => u.IdRolNavigation?.NombreRol == filtrarRol).ToList();

            if (!string.IsNullOrEmpty(filtrarEstado))
            {
                bool estado = filtrarEstado == "1";
                usuarios = usuarios.Where(u => u.Estado == estado).ToList();
            }

            var viewModel = usuarios.Select(u => new UsuarioViewModel
            {
                IdUsuario = u.IdUsuario,
                NombreUsuario = u.NombreUsuario,
                Telefono = u.Telefono,
                IdRol = u.IdRol,
                IdEmpleado = u.IdEmpleado,
                RolNombre = u.IdRolNavigation?.NombreRol ?? "",
                FechaRegistro = u.FechaRegistro,
                Estado = u.Estado ?? false
            }).ToList();


            return View(viewModel);
        }

        // -------------------- FORMULARIO REGISTRO --------------------
        [HttpGet]
        public async Task<IActionResult> Registrarusuario()
        {
            var model = new UsuarioViewModel
            {
                ListaRoles = (await _usuarioService.ObtenerRoles())
                    .Select(r => new SelectListItem { Value = r.IdRol.ToString(), Text = r.NombreRol }).ToList(),

                ListaEmpleados = (await _usuarioService.ObtenerEmpleados())
                    .Select(e => new SelectListItem { Value = e.IdEmpleado.ToString(), Text = e.NombreCompleto }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrarusuario(UsuarioViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.ListaRoles = (await _usuarioService.ObtenerRoles())
                    .Select(r => new SelectListItem { Value = r.IdRol.ToString(), Text = r.NombreRol }).ToList();

                model.ListaEmpleados = (await _usuarioService.ObtenerEmpleados())
                    .Select(e => new SelectListItem { Value = e.IdEmpleado.ToString(), Text = e.NombreCompleto }).ToList();

                return View(model);
            }

            var usuario = new Usuario
            {
                IdEmpleado = model.IdEmpleado,
                NombreUsuario = model.NombreUsuario,
                Contraseña = BCrypt.Net.BCrypt.HashPassword(model.Contraseña), // <-- hash
                Correo = model.Correo,
                Telefono = model.Telefono,
                IdRol = model.IdRol,
                Estado = model.Estado,
                FechaRegistro = DateTime.Now
            };


            await _usuarioService.CrearUsuario(usuario);
            return RedirectToAction("Index");
        }

        // -------------------- EDITAR (PARCIAL Y POST) --------------------
        [HttpGet]
        public async Task<IActionResult> EditarUsuarioParcial(int id)
        {
            var usuario = await _usuarioService.ObtenerPorId(id);
            if (usuario == null)
                return NotFound();

            var model = new UsuarioViewModel
            {
                IdUsuario = usuario.IdUsuario,
                NombreUsuario = usuario.NombreUsuario,
                Contraseña = usuario.Contraseña,
                Telefono = usuario.Telefono,
                Estado = usuario.Estado ?? false,
                IdRol = usuario.IdRol,
                IdEmpleado = usuario.IdEmpleado,
                ListaRoles = (await _usuarioService.ObtenerRoles())
        .Select(r => new SelectListItem { Value = r.IdRol.ToString(), Text = r.NombreRol }).ToList()
            };


            return PartialView("_EditarUsuarioParcial", model);
        }

        [HttpPost]
        public async Task<IActionResult> ActualizarUsuario(UsuarioViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Datos inválidos");

            var usuario = await _usuarioService.ObtenerPorId(model.IdUsuario);
            if (usuario == null)
                return NotFound();

            try
            {
                usuario.NombreUsuario = model.NombreUsuario;

                // Solo actualiza contraseña si el usuario escribió algo nuevo
                if (!string.IsNullOrEmpty(model.Contraseña))
                {
                    usuario.Contraseña = BCrypt.Net.BCrypt.HashPassword(model.Contraseña);
                }


                usuario.Telefono = model.Telefono;
                usuario.Estado = model.Estado;
                usuario.IdRol = model.IdRol;

                await _usuarioService.Actualizar(usuario);
                return Ok();
            }
            catch (DbUpdateException ex)
            {
                return BadRequest(ex.InnerException?.Message ?? ex.Message);
            }
        }



        // -------------------- ELIMINAR --------------------
        [HttpGet]
        public async Task<IActionResult> EliminarUsuario(int id)
        {
            await _usuarioService.Eliminar(id);
            return Ok();
        }
    }
}
