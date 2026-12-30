using Azure;
using Biblioteca360.Web1.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Biblioteca360.Web1.Controllers
{
    [Authorize(Roles = "Administrador,Direccion")]
    public class InformesBlobController : Controller
    {
        private readonly InformeBlobServicio servicio;

        // Constructor

        public InformesBlobController(
            InformeBlobServicio servicio)
        {
            this.servicio = servicio;
        }

        // Mostrar la página de informes

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // Generar y descargar el informe

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Generar(
            CancellationToken ct)
        {
            try
            {
                // Generar y guardar en Azurite

                var nombre =
                    await servicio.GenerarAsync(ct);

                // Descargar el contenido almacenado

                var bytes =
                    await servicio.DescargarAsync(
                        nombre, ct);

                // Entregar el archivo al navegador

                return File(
                    bytes,
                    "application/json",
                    nombre);
            }
            catch (RequestFailedException)
            {
                Response.StatusCode = 503;

                ViewData["Error"] =
                    "El almacenamiento Azurite no está disponible.";

                return View("Index");
            }
            catch (SqlException)
            {
                Response.StatusCode = 503;

                ViewData["Error"] =
                    "No se pudo consultar la base de datos.";

                return View("Index");
            }
        }
    }
}
