using Biblioteca360.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca360.Testss
{
    public class SocioAdultoTests
    {
        [Theory]
        [InlineData(-3, 0)]
        [InlineData(0, 0)]
        [InlineData(1, 50)]
        [InlineData(6, 300)]
        [InlineData(10, 500)]
        public void CalcularMultaAdulto_RetornaImporteCorrecto(
        int diasRetraso, int centimosEsperados)
        {
            // Arrange
            var socio = new SocioAdulto();

            decimal esperado = centimosEsperados / 100m;

            // Act
            decimal resultado =
                socio.CalcularMulta(diasRetraso);

            // Assert
            Assert.Equal(esperado, resultado);
        }

        [Fact]
        public void SocioAdulto_HeredaDeSocio()
        {
            var socio = new SocioAdulto();

            Assert.IsAssignableFrom<Socio>(socio);
        }
    }
}
