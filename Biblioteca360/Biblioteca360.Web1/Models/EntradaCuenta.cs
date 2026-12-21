using System.ComponentModel.DataAnnotations;

namespace Biblioteca360.Web1.Models
{
    public class EntradaCuenta
    {
                
            [Required(ErrorMessage = "El correo es obligatorio")]
            [EmailAddress(ErrorMessage = "Introduce un correo válido")]
            [StringLength(254)]
            [Display(Name = "Correo electrónico")]
            public string Correo { get; set; } = "";

            [Required(ErrorMessage = "La contraseña es obligatoria")]
            [DataType(DataType.Password)]
            [StringLength(256)]
            [Display(Name = "Contraseña")]
            public string Clave { get; set; } = "";        
    }
}
