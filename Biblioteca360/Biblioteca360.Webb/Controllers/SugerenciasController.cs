using Biblioteca360.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca360.Web.Controllers
{
    public class SugerenciasController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View(new Sugerencia());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(Sugerencia sugerencia)
        {
            if (!ModelState.IsValid)
            {
                return View(sugerencia);
            }

            return Content(
                "Sugerencia validada correctamente. " +
                "No se ha guardado en una base de datos.");
        }
    }
}
