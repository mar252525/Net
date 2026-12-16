using System.ComponentModel.DataAnnotations;

namespace Biblioteca360.Web1.Models
{
    public class PrestamoFormularioViewModel
    {
        [Required(ErrorMessage = "Selecciona un socio")]
        [Range(1, int.MaxValue)]
        [Display(Name = "Socio")]
        public int? SocioId { get; set; }

        [Required(ErrorMessage = "Selecciona un libro")]
        [Range(1, int.MaxValue)]
        [Display(Name = "Libro")]
        public int? LibroId { get; set; }
    }
}
