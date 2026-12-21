using Biblioteca360.Core;
using Biblioteca360.Servicios;
using Biblioteca360.Web1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Biblioteca360.Web1.Controllers
{
    [Authorize(Roles = "Administrador,Bibliotecario")]    
    public class PracticaController : Controller
    {
        private readonly LibroServicio servicio;

        // CONSTRUCTOR

        public PracticaController(LibroServicio servicio)
        {
            this.servicio = servicio;
        }

        // MOSTRAR Y BUSCAR LIBROS - GET

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Index(string? texto)
        {
            var libros = servicio.Buscar(texto);

            ViewData["Texto"] = texto;

            return View(libros);
        }

        // MOSTRAR FORMULARIO DE REGISTRO - GET

        [HttpGet]
        public IActionResult Crear()
        {
            return View(new LibroAltaViewModel());
        }

        // REGISTRAR LIBRO - POST

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(LibroAltaViewModel modelo)
        {
            // Validar el formulario

            if (!ModelState.IsValid || modelo.Año == null)
            {
                return View(modelo);
            }

            try
            {
                // Crear una entidad Libro

                var libro = new Libro
                {
                    Titulo = modelo.Titulo.Trim(),
                    Autor = modelo.Autor.Trim(),
                    Genero = modelo.Genero.Trim(),
                    Anio = modelo.Año.Value
                };

                // Guardar el libro en SQLite

                servicio.Agregar(libro);

                // Mensaje de confirmación

                TempData["Aviso"] =
                    "Libro registrado correctamente";

                // Volver al catálogo

                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);

                return View(modelo);
            }
        }

        // MOSTRAR FORMULARIO DE EDICIÓN - GET

        [HttpGet]
        public IActionResult Editar(int id)
        {
            // Buscar el libro por ID

            var libro = servicio.Obtener(id);

            if (libro == null)
            {
                return NotFound();
            }

            // Conservar el ID del libro

            ViewData["Id"] = libro.Id;

            // Cargar los datos existentes

            var modelo = new LibroAltaViewModel
            {
                Titulo = libro.Titulo,
                Autor = libro.Autor,
                Genero = libro.Genero,
                Año = libro.Anio
            };

            return View(modelo);
        }

        // ACTUALIZAR LIBRO - POST

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(
            [FromRoute] int id,
            LibroAltaViewModel modelo)
        {
            // Conservar el ID

            ViewData["Id"] = id;

            // Validar el formulario

            if (!ModelState.IsValid || modelo.Año == null)
            {
                return View(modelo);
            }

            try
            {
                // Preparar el libro actualizado

                var libro = new Libro
                {
                    Id = id,
                    Titulo = modelo.Titulo.Trim(),
                    Autor = modelo.Autor.Trim(),
                    Genero = modelo.Genero.Trim(),
                    Anio = modelo.Año.Value
                };

                // Actualizar los datos en SQLite

                servicio.Actualizar(libro);

                // Mensaje de confirmación

                TempData["Aviso"] =
                    "Libro actualizado correctamente";

                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);

                return View(modelo);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);

                return View(modelo);
            }
        }

        // MOSTRAR CONFIRMACIÓN DE ELIMINACIÓN - GET

        [Authorize(Roles = "Administrador")]
        [HttpGet]
        public IActionResult Eliminar(int id)
        {
            // Buscar el libro

            var libro = servicio.Obtener(id);

            if (libro == null)
            {
                return NotFound();
            }

            // Mostrar la vista de confirmación

            return View(libro);
        }

        // CONFIRMAR ELIMINACIÓN - POST

        [Authorize(Roles = "Administrador")]
        [HttpPost]
        [ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public IActionResult EliminarConfirmado(
            [FromRoute] int id)
        {
            try
            {
                // Eliminar el libro

                servicio.Eliminar(id);

                TempData["Aviso"] =
                    "Libro eliminado correctamente";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            // Volver al catálogo

            return RedirectToAction(nameof(Index));
        }
    }
}

