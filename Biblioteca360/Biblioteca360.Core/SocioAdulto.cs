using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca360.Core
{
    public class SocioAdulto : Socio
    {
        public override decimal CalcularMulta(int diasRetraso)
        {
            return Math.Max(0, diasRetraso) * 0.50m;
        }
    }
}
