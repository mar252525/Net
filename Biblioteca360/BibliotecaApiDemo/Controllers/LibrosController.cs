using Microsoft.AspNetCore.Mvc;

namespace BibliotecaApiDemo.Controllers
{
    
    
        // DTO: información pública de un libro

        public record LibroDto(
            int Id,
            string Titulo,
            string Autor,
            bool Disponible);

        [ApiController]
        [Route("api/libros")]
        public class LibrosController : ControllerBase
        {
            // Datos de ejemplo

            private static readonly LibroDto[] Libros =
            {
            new(1, "El Quijote", "Cervantes", true),

            new(2, "Patria", "Aramburu", true),

            new(3, "Reina Roja", "Gómez-Jurado", false)
        };

            // CONSULTAR TODOS LOS LIBROS

            [HttpGet]
            public ActionResult<LibroDto[]> Obtener()
            {
                return Ok(Libros);
            }

            // CONSULTAR UN LIBRO POR ID

            [HttpGet("{id:int}")]
            public ActionResult<LibroDto> ObtenerPorId(int id)
            {
                var libro = Libros.FirstOrDefault(
                    l => l.Id == id);

                if (libro == null)
                {
                    return NotFound();
                }

                return Ok(libro);
            }
        }
    
}
