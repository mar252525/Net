using Biblioteca360.Core;
using Biblioteca360.Servicios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca360.Testss
{
    public class SocioServicioTests
    {
        [Fact]
        public void Registrar_NombreVacio_GeneraExcepcion()
        {
            // Arrange
            var servicio = new SocioServicio();

            var socio = new Socio
            {
                Nombre = "",
                Correo = "prueba@ejemplo.com"
            };

            // Act
            var excepcion = Assert.Throws<ArgumentException>(
                () => servicio.Registrar(socio));

            // Assert
            Assert.Equal(
                "El nombre es obligatorio",
                excepcion.Message);
        }

        [Fact]
        public void Registrar_NombreConEspacios_GeneraExcepcion()
        {
            var servicio = new SocioServicio();

            var socio = new Socio
            {
                Nombre = "   "
            };

            Assert.Throws<ArgumentException>(
                () => servicio.Registrar(socio));
        }

        [Fact]
        public void RegistrarPorTipo_TipoIncorrecto_GeneraExcepcion()
        {
            var servicio = new SocioServicio();

            var excepcion = Assert.Throws<ArgumentException>(
                () => servicio.RegistrarPorTipo(
                    "Ana",
                    "ana@ejemplo.com",
                    "Desconocido"));

            Assert.Equal(
                "Tipo de socio no válido",
                excepcion.Message);
        }

        [Fact]
        public void RegistrarPorTipo_NombreVacio_GeneraExcepcion()
        {
            var servicio = new SocioServicio();

            var excepcion = Assert.Throws<ArgumentException>(
                () => servicio.RegistrarPorTipo(
                    "",
                    "prueba@ejemplo.com",
                    "Infantil"));

            Assert.Equal(
                "El nombre es obligatorio",
                excepcion.Message);
        }
    }
}
