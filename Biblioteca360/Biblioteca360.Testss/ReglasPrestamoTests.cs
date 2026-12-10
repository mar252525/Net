using Biblioteca360.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Biblioteca360.Testss
{
    public class ReglasPrestamoTests
    {
        [Fact]
        public void DevolucionATiempo_NoGeneraMulta()
        {
            var vencimiento = new DateTime(2026, 12, 15);
            var devolucion = new DateTime(2026, 12, 14);

            decimal resultado =
                ReglasPrestamo.CalcularMulta(
                    vencimiento, devolucion);

            Assert.Equal(0m, resultado);
        }

        [Fact]
        public void SeisDiasRetraso_GeneranTresEuros()
        {
            var vencimiento = new DateTime(2026, 12, 15);
            var devolucion = new DateTime(2026, 12, 21);

            decimal resultado =
                ReglasPrestamo.CalcularMulta(
                    vencimiento, devolucion);

            Assert.Equal(3m, resultado);
        }

        [Fact]
        public void DevolucionEnFecha_NoGeneraMulta()
        {
            var fecha = new DateTime(2026, 12, 15);

            Assert.Equal(0m,
                ReglasPrestamo.CalcularMulta(fecha, fecha));
        }
    }
}
