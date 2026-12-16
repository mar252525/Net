using System.ComponentModel.DataAnnotations;

namespace Biblioteca360.Web1.Models
{
    public class SocioFormularioViewModel
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(120)]
        public string Nombre { get; set; } = "";

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(
            ErrorMessage = "Introduce un correo válido")]
        [StringLength(254)]
        [Display(Name = "Correo electrónico")]
        public string Correo { get; set; } = "";

        [Required(ErrorMessage = "Selecciona un tipo")]
        [RegularExpression(
            "^(General|Adulto|Infantil)$",
            ErrorMessage = "Tipo de socio no válido")]
        [Display(Name = "Tipo de socio")]
        public string Tipo { get; set; } = "General";
    }
}
