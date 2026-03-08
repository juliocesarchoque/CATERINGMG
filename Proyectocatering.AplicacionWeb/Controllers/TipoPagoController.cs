using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyectocatering.AplicacionWeb.Models;
using Proyectocatering.DAL.DBCONTEXT;
using Proyectocatering.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Proyectocatering.AplicacionWeb.Controllers
{
    public class TipoPagoController : Controller
    {
        private readonly CateringMgContext _context;

        public TipoPagoController(CateringMgContext context)
        {
            _context = context;
        }

        // GET: Index
        public async Task<IActionResult> Index()
        {
            var lista = await _context.TipoPagos
                .Select(tp => new TipoPagoViewModel
                {
                    IdTipoPago = tp.IdTipoPago,
                    Nombre = tp.Nombre
                })
                .ToListAsync();

            return View("~/Views/TipoPago/Index.cshtml", lista);
        }

        // GET: Registrar
        public IActionResult Registrar()
        {
            return View();
        }

        // POST: Registrar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(TipoPagoViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var nuevo = new TipoPago
            {
                Nombre = model.Nombre
            };

            _context.TipoPagos.Add(nuevo);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Editar
        public async Task<IActionResult> Editar(int id)
        {
            var tipo = await _context.TipoPagos.FindAsync(id);
            if (tipo == null) return NotFound();

            var model = new TipoPagoViewModel
            {
                IdTipoPago = tipo.IdTipoPago,
                Nombre = tipo.Nombre
            };

            return View(model);
        }

        // POST: Editar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(TipoPagoViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var tipo = await _context.TipoPagos.FindAsync(model.IdTipoPago);
            if (tipo == null) return NotFound();

            tipo.Nombre = model.Nombre;

            _context.TipoPagos.Update(tipo);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Eliminar
        public async Task<IActionResult> Eliminar(int id)
        {
            var tipo = await _context.TipoPagos.FindAsync(id);
            if (tipo == null) return NotFound();

            var model = new TipoPagoViewModel
            {
                IdTipoPago = tipo.IdTipoPago,
                Nombre = tipo.Nombre
            };

            return View(model);
        }

        // POST: Eliminar
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            var tipo = await _context.TipoPagos.FindAsync(id);
            if (tipo == null) return NotFound();

            _context.TipoPagos.Remove(tipo);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
