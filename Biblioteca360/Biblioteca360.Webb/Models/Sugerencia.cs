using System.ComponentModel.DataAnnotations;

namespace Biblioteca360.Web.Models
{
    public class Sugerencia
    {
        [Required(ErrorMessage = "Introduce tu nombre")]
        [StringLength(100)]
        public string Nombre { get; set; } = "";

        [Required(ErrorMessage = "Introduce un mensaje")]
        [StringLength(500)]
        public string Mensaje { get; set; } = "";
    }
}
