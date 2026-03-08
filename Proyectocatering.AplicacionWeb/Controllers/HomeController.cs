using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Proyectocatering.AplicacionWeb.Controllers
{
    [Authorize] // Solo usuarios logueados acceden
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
