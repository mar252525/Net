using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca360.Core
{
    public static class ReglasPrestamo
    {
        public const int MaximoPrestamos = 3;

        public const int DiasPrestamo = 15;

        public const decimal MultaDiaria = 0.50m;

        public static decimal CalcularMulta(
            DateTime vencimiento,
            DateTime devolucion)
        {
            int retraso = Math.Max(0,
                (devolucion.Date -
                 vencimiento.Date).Days);

            return retraso * MultaDiaria;
        }
    }
}
