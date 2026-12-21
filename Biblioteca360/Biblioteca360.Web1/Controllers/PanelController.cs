using Biblioteca360.Servicios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Biblioteca360.Web1.Controllers
{
    [Authorize(Roles = "Administrador,Direccion")]
    public class PanelController : Controller
    {
        private readonly EstadisticaServicio estadisticas;
        private readonly PrestamoServicio prestamos;

        // INYECCIÓN DE DEPENDENCIAS

        public PanelController(
            EstadisticaServicio estadisticas,
            PrestamoServicio prestamos)
        {
            this.estadisticas = estadisticas;
            this.prestamos = prestamos;
        }

        // MOSTRAR PANEL DE ESTADÍSTICAS

        [HttpGet]
        public IActionResult Index()
        {
            var resumen = estadisticas.ObtenerResumen();

            return View(resumen);
        }

        // MOSTRAR HISTORIAL DE PRÉSTAMOS

        [HttpGet]
        public IActionResult Historial(string? estado)
        {
            var historial = prestamos.ObtenerHistorial();

            // Comprobar el filtro recibido
            estado = estado switch
            {
                "activos" => "activos",
                "devueltos" => "devueltos",
                "vencidos" => "vencidos",
                _ => "todos"
            };

            // Aplicar el filtro

            switch (estado)
            {
                case "activos":

                    historial = historial
                        .Where(p => p.FechaDevolucion == null)
                        .ToList();

                    break;

                case "devueltos":

                    historial = historial
                        .Where(p => p.FechaDevolucion != null)
                        .ToList();

                    break;

                case "vencidos":

                    historial = historial
                        .Where(p =>
                            p.FechaDevolucion == null &&
                            p.FechaVencimiento.Date < DateTime.Today)
                        .ToList();

                    break;
            }

            // Conservar el filtro seleccionado
            ViewData["Estado"] = estado;

            return View(historial);
        }
    }
}
