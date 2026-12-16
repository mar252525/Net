using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca360.Core
{
    public class Socio
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string Correo { get; set; } = "";
        public bool Activo { get; set; } = true;

        public virtual decimal CalcularMulta(int diasRetraso)
        {
            return Math.Max(0, diasRetraso) * 0.50m;
        }
    }
}
