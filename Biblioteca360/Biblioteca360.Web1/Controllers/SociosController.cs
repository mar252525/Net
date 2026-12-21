using Biblioteca360.Core;
using Biblioteca360.Servicios;
using Biblioteca360.Web1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Biblioteca360.Web1.Controllers
{
    [Authorize(Roles = "Administrador,Bibliotecario")]
    public class SociosController : Controller
    {
        private readonly SocioServicio servicio;

        // CONSTRUCTOR

        public SociosController(SocioServicio servicio)
        {
            this.servicio = servicio;
        }

        // MOSTRAR SOCIOS - GET

        [HttpGet]
        public IActionResult Index()
        {
            var socios = servicio.ObtenerTodos();

            return View(socios);
        }

        // MOSTRAR FORMULARIO DE REGISTRO - GET

        [HttpGet]
        public IActionResult Crear()
        {
            ViewData["Accion"] = "Crear";

            return View(
                "Formulario",
                new SocioFormularioViewModel());
        }

        // REGISTRAR SOCIO - POST

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(
            SocioFormularioViewModel modelo)
        {
            ViewData["Accion"] = "Crear";

            if (!ModelState.IsValid)
            {
                return View("Formulario", modelo);
            }

            try
            {
                servicio.RegistrarPorTipo(
                    modelo.Nombre,
                    modelo.Correo,
                    modelo.Tipo);

                TempData["Aviso"] =
                    "Socio registrado correctamente";

                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);

                return View("Formulario", modelo);
            }
        }

        // MOSTRAR FORMULARIO DE EDICIÓN - GET

        [HttpGet]
        public IActionResult Editar(int id)
        {
            var socio = servicio.Obtener(id);

            if (socio == null)
            {
                return NotFound();
            }

            ViewData["Accion"] = "Editar";
            ViewData["Id"] = socio.Id;

            var modelo = new SocioFormularioViewModel
            {
                Nombre = socio.Nombre,
                Correo = socio.Correo,
                Tipo = SocioServicio.TipoDe(socio)
            };

            return View("Formulario", modelo);
        }

        // ACTUALIZAR SOCIO - POST

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(
            [FromRoute] int id,
            SocioFormularioViewModel modelo)
        {
            var existente = servicio.Obtener(id);

            if (existente == null)
            {
                return NotFound();
            }

            ViewData["Accion"] = "Editar";
            ViewData["Id"] = id;

            // Conservar el tipo original

            modelo.Tipo = SocioServicio.TipoDe(existente);

            ModelState.Remove(
                nameof(SocioFormularioViewModel.Tipo));

            if (!ModelState.IsValid)
            {
                return View("Formulario", modelo);
            }

            try
            {
                var socio = new Socio
                {
                    Id = id,
                    Nombre = modelo.Nombre,
                    Correo = modelo.Correo
                };

                servicio.Actualizar(socio);

                TempData["Aviso"] =
                    "Socio actualizado correctamente";

                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);

                return View("Formulario", modelo);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);

                return View("Formulario", modelo);
            }
        }

        // ACTIVAR O DESACTIVAR SOCIO - POST

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CambiarEstado(
            [FromRoute] int id,
            bool? activo)
        {
            if (!ModelState.IsValid || activo == null)
            {
                return BadRequest();
            }

            try
            {
                servicio.CambiarEstado(id, activo.Value);

                TempData["Aviso"] = activo.Value
                    ? "Socio activado correctamente"
                    : "Socio desactivado correctamente";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
