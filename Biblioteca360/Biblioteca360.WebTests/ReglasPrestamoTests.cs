using Biblioteca360.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Biblioteca360.WebTests
{
    public class ReglasPrestamoTests
    {
        [Fact]
        public void DevolucionATiempo_NoGeneraMulta()
        {
            // ARRANGE: Preparar los datos

            var vencimiento =
                new DateTime(2026, 12, 15);

            var devolucion =
                new DateTime(2026, 12, 14);

            // ACT: Ejecutar el método

            decimal resultado =
                ReglasPrestamo.CalcularMulta(
                    vencimiento, devolucion);

            // ASSERT: Comprobar el resultado

            Assert.Equal(0m, resultado);
        }

        [Fact]
        public void SeisDiasRetraso_GeneranTresEuros()
        {
            // ARRANGE

            var vencimiento =
                new DateTime(2026, 12, 15);

            var devolucion =
                new DateTime(2026, 12, 21);

            // ACT

            decimal resultado =
                ReglasPrestamo.CalcularMulta(
                    vencimiento, devolucion);

            // ASSERT

            Assert.Equal(3m, resultado);
        }

        [Fact]
        public void DevolucionEnFecha_NoGeneraMulta()
        {
            // ARRANGE

            var fecha =
                new DateTime(2026, 12, 15);

            // ACT

            decimal resultado =
                ReglasPrestamo.CalcularMulta(
                    fecha, fecha);

            // ASSERT

            Assert.Equal(0m, resultado);
        }
    }
}
