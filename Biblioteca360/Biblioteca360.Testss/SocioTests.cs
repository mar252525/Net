using Biblioteca360.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Biblioteca360.Testss
{
    public class SocioTests
    {
        [Fact]
        public void CalcularMulta_SeisDias_RetornaTresEuros()
        {
            // Arrange
            var socio = new Socio();

            int diasRetraso = 6;
            decimal esperado = 3.00m;

            // Act
            decimal resultado =
                socio.CalcularMulta(diasRetraso);

            // Assert
            Assert.Equal(esperado, resultado);
        }
    }
}
