using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyectocatering.AplicacionWeb.Models;
using Proyectocatering.DAL.DBCONTEXT;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Proyectocatering.AplicacionWeb.Controllers
{
    public class AccountController : Controller
    {
        private readonly CateringMgContext _context;

        public AccountController(CateringMgContext context)
        {
            _context = context;
        }

        // GET: /Account/Login
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            // Si ya está autenticado, redirigir al dashboard
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Dashboard");
            }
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

            // Verificar si el usuario está activo
            if (usuario.Estado == false)
            {
                ModelState.AddModelError("", "Usuario inactivo. Contacte al administrador.");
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

            // Validar que el usuario tenga un empleado asociado
            if (usuario.IdEmpleadoNavigation == null)
            {
                ModelState.AddModelError("", "El usuario no tiene un empleado asociado. Contacte al administrador.");
                return View(model);
            }

            // Crear claims con toda la información necesaria
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
                new Claim("IdUsuario", usuario.IdUsuario.ToString()),
                new Claim(ClaimTypes.Name, usuario.NombreUsuario),
                new Claim(ClaimTypes.Role, usuario.IdRolNavigation.NombreRol),
                new Claim("IdRol", usuario.IdRol.ToString()),
                new Claim("EmpleadoId", usuario.IdEmpleadoNavigation.IdEmpleado.ToString()),
                new Claim("NombreCompleto", usuario.IdEmpleadoNavigation.NombreCompleto),
                new Claim("Cargo", usuario.IdEmpleadoNavigation.Cargo ?? ""),
                new Claim(ClaimTypes.Email, usuario.Correo ?? usuario.IdEmpleadoNavigation.Correo ?? ""),
                new Claim("UrlFoto", usuario.UrlFoto ?? "/img/undraw_profile.svg"),
                new Claim("Permisos", usuario.IdRolNavigation.Permisos ?? "")
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = model.Recordarme,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            // Registrar en bitácora (si tienes el servicio implementado)
            try
            {
                var bitacora = new Proyectocatering.Entity.Bitacora
                {
                    IdUsuario = usuario.IdUsuario,
                    Accion = "Login",
                    Descripcion = $"Inicio de sesión exitoso - Rol: {usuario.IdRolNavigation.NombreRol}",
                    FechaHora = DateTime.Now,
                    DireccionIp = HttpContext.Connection.RemoteIpAddress?.ToString()
                };
                _context.Bitacoras.Add(bitacora);
                await _context.SaveChangesAsync();
            }
            catch { /* Si falla la bitácora, continuar */ }

            // Redirigir al Dashboard
            return RedirectToAction("Index", "Dashboard");
        }

        // GET: /Account/Logout
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            try
            {
                var userId = User.FindFirst("IdUsuario")?.Value;
                if (!string.IsNullOrEmpty(userId))
                {
                    // Registrar logout en bitácora
                    var bitacora = new Proyectocatering.Entity.Bitacora
                    {
                        IdUsuario = int.Parse(userId),
                        Accion = "Logout",
                        Descripcion = "Cierre de sesión",
                        FechaHora = DateTime.Now,
                        DireccionIp = HttpContext.Connection.RemoteIpAddress?.ToString()
                    };
                    _context.Bitacoras.Add(bitacora);
                    await _context.SaveChangesAsync();
                }
            }
            catch { /* Si falla la bitácora, continuar */ }

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        // GET: /Account/AccesoDenegado
        [AllowAnonymous]
        public IActionResult AccesoDenegado()
        {
            return View();
        }
    }
}