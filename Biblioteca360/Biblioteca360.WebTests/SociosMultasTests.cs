using Biblioteca360.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca360.WebTests
{
    public class SociosMultasTests
    {
        // PRUEBAS PARA SOCIOS GENERALES

        [Theory]
        [InlineData(-2, 0)]
        [InlineData(0, 0)]
        [InlineData(1, 50)]
        [InlineData(6, 300)]
        public void SocioGeneral_CalculaMultaCorrectamente(
            int diasRetraso,
            int esperadoCentimos)
        {
            // Arrange
            var socio = new Socio();

            // Act
            decimal resultado =
                socio.CalcularMulta(diasRetraso);

            // Assert
            Assert.Equal(
                esperadoCentimos / 100m,
                resultado);
        }

        // PRUEBAS PARA SOCIOS ADULTOS

        [Theory]
        [InlineData(-2, 0)]
        [InlineData(0, 0)]
        [InlineData(1, 50)]
        [InlineData(6, 300)]
        public void SocioAdulto_CalculaMultaCorrectamente(
            int diasRetraso,
            int esperadoCentimos)
        {
            // Arrange
            var socio = new SocioAdulto();

            // Act
            decimal resultado =
                socio.CalcularMulta(diasRetraso);

            // Assert
            Assert.Equal(
                esperadoCentimos / 100m,
                resultado);
        }

        // PRUEBAS PARA SOCIOS INFANTILES

        [Theory]
        [InlineData(-2, 0)]
        [InlineData(0, 0)]
        [InlineData(1, 25)]
        [InlineData(6, 150)]
        public void SocioInfantil_CalculaMultaCorrectamente(
            int diasRetraso,
            int esperadoCentimos)
        {
            // Arrange
            var socio = new SocioInfantil();

            // Act
            decimal resultado =
                socio.CalcularMulta(diasRetraso);

            // Assert
            Assert.Equal(
                esperadoCentimos / 100m,
                resultado);
        }

        // PRUEBA DE POLIMORFISMO

        [Fact]
        public void Polimorfismo_AplicaTarifaDelTipoDeSocio()
        {
            // Arrange
            Socio general = new Socio();

            Socio adulto = new SocioAdulto();

            Socio infantil = new SocioInfantil();

            // Act
            decimal multaGeneral =
                general.CalcularMulta(6);

            decimal multaAdulto =
                adulto.CalcularMulta(6);

            decimal multaInfantil =
                infantil.CalcularMulta(6);

            // Assert
            Assert.Equal(3m, multaGeneral);

            Assert.Equal(3m, multaAdulto);

            Assert.Equal(1.50m, multaInfantil);
        }
    }
}
