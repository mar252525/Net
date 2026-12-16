using Biblioteca360.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca360.Web.Controllers
{
    public class LibrosController : Controller
    {
        private static List<Libro> ObtenerLibros()
        {
            return new List<Libro>
        {
            new Libro
            {
                Id = 1,
                Titulo = "El Quijote",
                Autor = "Miguel de Cervantes",
                Disponible = true
            },
            new Libro
            {
                Id = 2,
                Titulo = "Patria",
                Autor = "Fernando Aramburu",
                Disponible = true
            },
            new Libro
            {
                Id = 3,
                Titulo = "Reina Roja",
                Autor = "Juan Gómez-Jurado",
                Disponible = false
            }
        };
        }

        public IActionResult Index(
            string? texto,
            string? estado)
        {
            var libros = ObtenerLibros();

            if (!string.IsNullOrWhiteSpace(texto))
            {
                texto = texto.Trim();

                libros = libros
                    .Where(l => l.Titulo.Contains(
                        texto,
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (estado == "disponibles")
            {
                libros = libros
                    .Where(l => l.Disponible)
                    .ToList();
            }
            else if (estado == "prestados")
            {
                libros = libros
                    .Where(l => !l.Disponible)
                    .ToList();
            }

            ViewBag.Texto = texto;
            ViewBag.Estado = estado;

            return View(libros);
        }

        public IActionResult Detalle(int id)
        {
            var libro = ObtenerLibros()
                .FirstOrDefault(l => l.Id == id);

            if (libro == null)
            {
                return NotFound();
            }

            return View(libro);
        }
    }
}
