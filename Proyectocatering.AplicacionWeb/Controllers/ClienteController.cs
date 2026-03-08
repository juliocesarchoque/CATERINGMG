using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyectocatering.DAL.DBCONTEXT;
using Proyectocatering.AplicacionWeb.Models;
using Proyectocatering.Entity;
using System.Linq;
using System.Threading.Tasks;
using Proyectocatering.BLL.Interfaces;
using System; // Para DateTime
using System.Security.Claims; // Para User.Claims

namespace Proyectocatering.AplicacionWeb.Controllers
{
    public class ClienteController : Controller
    {
        private readonly CateringMgContext _context;
        private readonly IBitacoraService _bitacoraService;

        public ClienteController(CateringMgContext context, IBitacoraService bitacoraService)
        {
            _context = context;
            _bitacoraService = bitacoraService;
        }

        public async Task<IActionResult> Index()
        {
            var clientes = await _context.Clientes
                .Select(c => new ClienteViewModel
                {
                    IdCliente = c.IdCliente,
                    NombreCompleto = c.NombreCompleto,
                    Telefono = c.Telefono,
                    Correo = c.Correo,
                    TipoCliente = c.TipoCliente,
                    Estado = c.Estado
                })
                .ToListAsync();

            return View(clientes);
        }

        // GET: Registrar
        public IActionResult Registrar()
        {
            return View();
        }

        // POST: Registrar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(ClienteViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var cliente = new Cliente
            {
                NombreCompleto = model.NombreCompleto,
                Telefono = model.Telefono,
                Correo = model.Correo,
                TipoCliente = model.TipoCliente,
                Estado = true
            };

            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();

            int idUsuario = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            await _bitacoraService.RegistrarMovimiento(
                idUsuario,
                "Registro de cliente",
                "Administración",
                $"Se registró cliente: {cliente.NombreCompleto}",
                "Inserción"
            );

            return RedirectToAction("Index");
        }

        // GET: Editar
        public async Task<IActionResult> Editar(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return NotFound();

            var model = new ClienteViewModel
            {
                IdCliente = cliente.IdCliente,
                NombreCompleto = cliente.NombreCompleto,
                Telefono = cliente.Telefono,
                Correo = cliente.Correo,
                TipoCliente = cliente.TipoCliente,
                Estado = cliente.Estado
            };

            return View(model);
        }

        // POST: Editar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(ClienteViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var cliente = await _context.Clientes.FindAsync(model.IdCliente);
            if (cliente == null) return NotFound();

            cliente.NombreCompleto = model.NombreCompleto;
            cliente.Telefono = model.Telefono;
            cliente.Correo = model.Correo;
            cliente.TipoCliente = model.TipoCliente;
            cliente.Estado = model.Estado;

            _context.Clientes.Update(cliente);
            await _context.SaveChangesAsync();

            int idUsuario = int.Parse(User.FindFirst("IdUsuario")?.Value ?? "0");
            await _bitacoraService.RegistrarMovimiento(
                idUsuario,
                "Actualización de cliente",
                "Administración",
                $"Se actualizó cliente ID: {cliente.IdCliente}, Nombre: {cliente.NombreCompleto}",
                "Actualización"
            );

            return RedirectToAction(nameof(Index));
        }

        // GET: Eliminar
        public async Task<IActionResult> Eliminar(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return NotFound();

            var model = new ClienteViewModel
            {
                IdCliente = cliente.IdCliente,
                NombreCompleto = cliente.NombreCompleto,
                Telefono = cliente.Telefono,
                Correo = cliente.Correo,
                TipoCliente = cliente.TipoCliente,
                Estado = cliente.Estado
            };

            return View(model);
        }

        // POST: Eliminar
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return NotFound();

            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();

            int idUsuario = int.Parse(User.FindFirst("IdUsuario")?.Value ?? "0");
            await _bitacoraService.RegistrarMovimiento(
                idUsuario,
                "Eliminación de cliente",
                "Administración",
                $"Se eliminó cliente ID: {cliente.IdCliente}, Nombre: {cliente.NombreCompleto}",
                "Eliminación"
            );

            return RedirectToAction(nameof(Index));
        }
    }
}
