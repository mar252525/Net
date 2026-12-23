using Biblioteca360.Servicios;
using Biblioteca360.Web1.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca360.Web1.Controllers
{
    [ApiController]
    [ApiExplorerSettings(GroupName = "v1")]
    [Route("api/estadisticas")]
    [Authorize(Roles = "Administrador,Direccion")]
    public class EstadisticasApiController : Controller
    {
        private readonly EstadisticaServicio servicio;

        public EstadisticasApiController(
            EstadisticaServicio servicio)
        {
            this.servicio = servicio;
        }

        // OBTENER ESTADÍSTICAS

        [HttpGet]
        [ProducesResponseType(typeof(EstadisticasDto), 200)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        public ActionResult<EstadisticasDto> Obtener()
        {
            var (total,
                 disponibles,
                 activos,
                 socios,
                 vencidos) = servicio.ObtenerResumen();

            var datos = new EstadisticasDto(
                total,
                disponibles,
                activos,
                socios,
                vencidos);

            return Ok(datos);
        }
    }
}
