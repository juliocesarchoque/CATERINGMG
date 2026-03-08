using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyectocatering.DAL.DBCONTEXT;
using Proyectocatering.Entity; // Asegúrate que aquí esté la entidad Receta
using System.Threading.Tasks;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Proyectocatering.AplicacionWeb.Models;

namespace Proyectocatering.AplicacionWeb.Controllers
{
    public class RecetaController : Controller
    {
        private readonly CateringMgContext _context;

        public RecetaController(CateringMgContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var recetas = await _context.Receta
                .Include(r => r.IdPlatoNavigation) // Asumiendo que la entidad Receta tiene la navegación a Plato
                .ToListAsync();

            return View(recetas);
        }
        // GET
        public IActionResult Create()
        {
            var model = new RecetaViewModel
            {
                ListaPlatos = _context.Platos.Select(p => new SelectListItem
                {
                    Value = p.IdPlato.ToString(),
                    Text = p.Nombre
                }).ToList()
            };

            return View(model);
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RecetaViewModel model)
        {
            if (ModelState.IsValid)
            {
                var receta = new Receta
                {
                    IdPlato = model.IdPlato,
                    Descripcion = model.Descripcion,
                    TiempoPreparacion = model.TiempoPreparacion,
                    Instrucciones = model.Instrucciones,
                    CostoEstimado = model.CostoEstimado
                };

                _context.Add(receta);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            model.ListaPlatos = _context.Platos.Select(p => new SelectListItem
            {
                Value = p.IdPlato.ToString(),
                Text = p.Nombre
            }).ToList();

            return View(model);
        }
        // GET: Receta/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var receta = await _context.Receta
                .Include(r => r.IdPlatoNavigation)
                .FirstOrDefaultAsync(m => m.IdReceta == id);

            if (receta == null)
                return NotFound();

            return View(receta);
        }

        // GET: Receta/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var receta = await _context.Receta.FindAsync(id);
            if (receta == null)
                return NotFound();

            var model = new RecetaViewModel
            {
                IdPlato = receta.IdPlato,
                Descripcion = receta.Descripcion,
                TiempoPreparacion = receta.TiempoPreparacion,
                Instrucciones = receta.Instrucciones,
                CostoEstimado = receta.CostoEstimado,
                ListaPlatos = _context.Platos.Select(p => new SelectListItem
                {
                    Value = p.IdPlato.ToString(),
                    Text = p.Nombre
                }).ToList()
            };

            return View(model);
        }

        // POST: Receta/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RecetaViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // Recarga la lista de platos en caso de error para el dropdown
                model.ListaPlatos = _context.Platos.Select(p => new SelectListItem
                {
                    Value = p.IdPlato.ToString(),
                    Text = p.Nombre
                }).ToList();

                return View(model);
            }

            var receta = await _context.Receta.FindAsync(id);
            if (receta == null)
                return NotFound();

            // Actualizar propiedades
            receta.IdPlato = model.IdPlato;
            receta.Descripcion = model.Descripcion;
            receta.TiempoPreparacion = model.TiempoPreparacion;
            receta.Instrucciones = model.Instrucciones;
            receta.CostoEstimado = model.CostoEstimado;

            try
            {
                _context.Update(receta);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RecetaExists(id))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Receta/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var receta = await _context.Receta
                .Include(r => r.IdPlatoNavigation)
                .FirstOrDefaultAsync(m => m.IdReceta == id);

            if (receta == null)
                return NotFound();

            return View(receta);
        }

        // POST: Receta/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var receta = await _context.Receta.FindAsync(id);
            if (receta == null)
            {
                // Puedes manejar el error con un mensaje o redirigir
                return NotFound();
            }

            _context.Receta.Remove(receta);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Receta eliminada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        private bool RecetaExists(int id)
        {
            return _context.Receta.Any(e => e.IdReceta == id);
        }



    }
}
