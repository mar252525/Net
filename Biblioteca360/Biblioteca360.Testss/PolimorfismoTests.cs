using Biblioteca360.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca360.Testss
{
    public class PolimorfismoTests
    {
        [Fact]
        public void SocioInfantil_UtilizaSuPropiaTarifa()
        {
            // Arrange
            Socio socio = new SocioInfantil();

            // Act
            decimal resultado = socio.CalcularMulta(6);

            // Assert
            Assert.Equal(1.50m, resultado);
        }

        [Fact]
        public void SocioAdulto_UtilizaSuPropiaTarifa()
        {
            Socio socio = new SocioAdulto();

            decimal resultado = socio.CalcularMulta(6);

            Assert.Equal(3.00m, resultado);
        }

        [Fact]
        public void ListaDeSocios_CalculaMultasSegunSuTipo()
        {
            // Arrange
            var socios = new List<Socio>
        {
            new Socio(),
            new SocioAdulto(),
            new SocioInfantil()
        };

            // Act
            decimal total = socios.Sum(
                s => s.CalcularMulta(6));

            // Assert
            Assert.Equal(7.50m, total);
        }
    }
}
