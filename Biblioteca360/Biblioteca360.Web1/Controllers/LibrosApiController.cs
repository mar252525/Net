using Biblioteca360.Servicios;
using Biblioteca360.Web1.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Biblioteca360.Web1.Controllers
{
    [ApiController]
    [ApiExplorerSettings(GroupName = "v1")]
    [Route("api/libros")]
    [AllowAnonymous]
    public class LibrosApiController : Controller
    {
        private readonly LibroServicio servicio;

        public LibrosApiController(LibroServicio servicio)
        {
            this.servicio = servicio;
        }

        // OBTENER TODOS LOS LIBROS

        [HttpGet]
        [ProducesResponseType(typeof(List<LibroDto>), 200)]
        public ActionResult<List<LibroDto>> Obtener()
        {
            // Obtener los IDs de los libros disponibles

            var disponibles = servicio.ObtenerDisponibles()
                .Select(l => l.Id)
                .ToHashSet();

            // Obtener todos los libros y convertirlos a DTO

            var datos = servicio.ObtenerTodos()
                .Select(l => new LibroDto(
                    l.Id,
                    l.Titulo,
                    l.Autor,
                    disponibles.Contains(l.Id)))
                .ToList();

            return Ok(datos);
        }

        // OBTENER UN LIBRO POR ID

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(LibroDto), 200)]
        [ProducesResponseType(404)]
        public ActionResult<LibroDto> ObtenerPorId(int id)
        {
            var libro = servicio.Obtener(id);

            if (libro == null)
            {
                return NotFound();
            }

            // Comprobar si el libro está disponible

            bool disponible = servicio.ObtenerDisponibles()
                .Any(l => l.Id == id);

            var datos = new LibroDto(
                libro.Id,
                libro.Titulo,
                libro.Autor,
                disponible);

            return Ok(datos);
        }
    }
}

