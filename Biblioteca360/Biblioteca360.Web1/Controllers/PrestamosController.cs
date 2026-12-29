using Biblioteca360.Servicios;
using Biblioteca360.Web1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Data.SqlClient;

namespace Biblioteca360.Web1.Controllers
{
    [Authorize(Roles = "Administrador,Bibliotecario")]
    public class PrestamosController : Controller
    {
        private readonly PrestamoServicio prestamos;
        private readonly LibroServicio libros;
        private readonly SocioServicio socios;

        // INYECCIÓN DE DEPENDENCIAS

        public PrestamosController(
            PrestamoServicio prestamos,
            LibroServicio libros,
            SocioServicio socios)
        {
            this.prestamos = prestamos;
            this.libros = libros;
            this.socios = socios;
        }

        // MOSTRAR PRÉSTAMOS ACTIVOS

        [HttpGet]
        public IActionResult Index()
        {
            return View(prestamos.ObtenerActivos());
        }

        // MOSTRAR FORMULARIO DE PRÉSTAMO

        [HttpGet]
        public IActionResult Crear()
        {
            var modelo = new PrestamoFormularioViewModel();

            CargarOpciones(modelo);

            return View(modelo);
        }

        // GUARDAR UN PRÉSTAMO

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(
            PrestamoFormularioViewModel modelo)
        {
            if (!ModelState.IsValid ||
                modelo.LibroId == null ||
                modelo.SocioId == null)
            {
                CargarOpciones(modelo);

                return View(modelo);
            }

            try
            {
                prestamos.Prestar(
                    modelo.LibroId.Value,
                    modelo.SocioId.Value);

                TempData["Aviso"] =
                    "Préstamo registrado correctamente";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("",
                    "No se pudo guardar el préstamo. " +
                    "Comprueba la disponibilidad del libro.");
            }

            CargarOpciones(modelo);

            return View(modelo);
        }

        // REGISTRAR DEVOLUCIÓN

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Devolver([FromRoute] int id)
        {
            try
            {
                decimal multa = prestamos.Devolver(id);

                string importe = multa.ToString(
                    "F2",
                    CultureInfo.GetCultureInfo("es-ES"));

                TempData["Aviso"] =
                    $"Libro devuelto correctamente. " +
                    $"Multa: {importe} €";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "No se pudo registrar la devolución.";
            }

            return RedirectToAction(nameof(Index));
        }

        // CARGAR LOS SELECTORES DEL FORMULARIO

        private void CargarOpciones(
            PrestamoFormularioViewModel modelo)
        {
            // Obtener socios activos
            ViewBag.Socios = new SelectList(
                socios.ObtenerActivos(),
                "Id",
                "Nombre",
                modelo.SocioId);

            // Obtener libros disponibles
            ViewBag.Libros = new SelectList(
                libros.ObtenerDisponibles(),
                "Id",
                "Titulo",
                modelo.LibroId);
        }
    }
}
