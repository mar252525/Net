using Biblioteca360.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca360.Testss
{
    public class SocioInfantilTests
    {
        [Theory]
        [InlineData(-3, 0)]
        [InlineData(0, 0)]
        [InlineData(1, 25)]
        [InlineData(6, 150)]
        [InlineData(10, 250)]
        public void CalcularMultaInfantil_RetornaImporteCorrecto(
       int diasRetraso, int centimosEsperados)
        {
            // Arrange
            var socio = new SocioInfantil();

            decimal esperado = centimosEsperados / 100m;

            // Act
            decimal resultado =
                socio.CalcularMulta(diasRetraso);

            // Assert
            Assert.Equal(esperado, resultado);
        }

        [Fact]
        public void SocioInfantil_HeredaDeSocio()
        {
            var socio = new SocioInfantil();

            Assert.IsAssignableFrom<Socio>(socio);
        }
    }
}
