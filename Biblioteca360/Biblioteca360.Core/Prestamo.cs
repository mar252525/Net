using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca360.Core
{
    public class Prestamo
    {
        public int Id { get; set; }
        public int LibroId { get; set; }
        public int SocioId { get; set; }

        public DateTime FechaPrestamo { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public DateTime? FechaDevolucion { get; set; }

        public Libro Libro { get; set; } = null!;
        public Socio Socio { get; set; } = null!;
    }
}
