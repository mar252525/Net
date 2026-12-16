using System.ComponentModel.DataAnnotations;

namespace Biblioteca360.Web1.Models
{
    public class LibroAltaViewModel
    {
        [Required(ErrorMessage = "El título es obligatorio")]
        [StringLength(200)]
        [Display(Name = "Título")]
        public string Titulo { get; set; } = "";

        [Required(ErrorMessage = "El autor es obligatorio")]
        [StringLength(150)]
        public string Autor { get; set; } = "";

        [Required(ErrorMessage = "El género es obligatorio")]
        [StringLength(100)]
        [Display(Name = "Género")]
        public string Genero { get; set; } = "";

        [Required(ErrorMessage = "El año es obligatorio")]
        [Range(1, 2100,
            ErrorMessage = "Introduce un año válido")]
        [Display(Name = "Año de publicación")]
        public int? Año { get; set; }
    }
}

