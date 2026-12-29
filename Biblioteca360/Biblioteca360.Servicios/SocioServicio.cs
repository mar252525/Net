using Biblioteca360.Core;
using Biblioteca360.Datos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca360.Servicios
{
    public class SocioServicio
    {
        private readonly IDbContextFactory<BibliotecaContext>? fabrica;

        public SocioServicio()
        {
        }

        public SocioServicio(
            IDbContextFactory<BibliotecaContext> fabrica)
        {
            this.fabrica = fabrica;
        }

        private BibliotecaContext CrearContexto()
        {
            if (fabrica != null)
            {
                return fabrica.CreateDbContext();
            }

            return new BibliotecaContext();
        }
        // OBTENER TODOS LOS SOCIOS

        public List<Socio> ObtenerTodos()
        {
            //using var db = new BibliotecaContext();
            using var db = CrearContexto();

            return db.Socios.AsNoTracking()
                .OrderBy(s => s.Nombre)
                .ToList();
        }

        // OBTENER SOCIOS ACTIVOS

        public List<Socio> ObtenerActivos()
        {
            //using var db = new BibliotecaContext();
            using var db = CrearContexto();

            return db.Socios.AsNoTracking()
                .Where(s => s.Activo)
                .OrderBy(s => s.Nombre)
                .ToList();
        }

        // OBTENER UN SOCIO POR ID

        public Socio? Obtener(int id)
        {
            //using var db = new BibliotecaContext();
            using var db = CrearContexto();

            return db.Socios.AsNoTracking()
                .SingleOrDefault(s => s.Id == id);
        }

        // IDENTIFICAR EL TIPO DE SOCIO

        public static string TipoDe(Socio socio)
        {
            return socio switch
            {
                SocioAdulto => "Adulto",

                SocioInfantil => "Infantil",

                _ => "General"
            };
        }

        // REGISTRAR SOCIO

        public void Registrar(Socio socio)
        {
            Validar(socio);

            //using var db = new BibliotecaContext();
            using var db = CrearContexto();

            socio.Nombre = socio.Nombre.Trim();
            socio.Correo = socio.Correo.Trim();

            db.Socios.Add(socio);

            db.SaveChanges();
        }

        // REGISTRAR SEGÚN EL TIPO DE SOCIO

        public void RegistrarPorTipo(
            string nombre,
            string correo,
            string tipo)
        {
            Socio socio = tipo switch
            {
                "Adulto" => new SocioAdulto(),

                "Infantil" => new SocioInfantil(),

                "General" => new Socio(),

                _ => throw new ArgumentException(
                    "Tipo de socio no válido")
            };

            socio.Nombre = nombre;
            socio.Correo = correo;
            socio.Activo = true;

            Registrar(socio);
        }

        // ACTUALIZAR SOCIO

        public void Actualizar(Socio socio)
        {
            Validar(socio);

            //using var db = new BibliotecaContext();
            using var db = CrearContexto();

            var existente = db.Socios.Find(socio.Id)
                ?? throw new InvalidOperationException(
                    "El socio no existe");

            existente.Nombre = socio.Nombre.Trim();

            existente.Correo = socio.Correo.Trim();

            db.SaveChanges();
        }

        // ACTIVAR O DESACTIVAR SOCIO

        public void CambiarEstado(int id, bool activo)
        {
            //using var db = new BibliotecaContext();
            using var db = CrearContexto();

            var socio = db.Socios.Find(id)
                ?? throw new InvalidOperationException(
                    "El socio no existe");

            socio.Activo = activo;

            db.SaveChanges();
        }

        // VALIDAR DATOS

        private static void Validar(Socio socio)
        {
            if (string.IsNullOrWhiteSpace(socio.Nombre))
            {
                throw new ArgumentException(
                    "El nombre es obligatorio");
            }

            if (socio.Nombre.Length > 120)
            {
                throw new ArgumentException(
                    "El nombre es demasiado largo");
            }

            if (string.IsNullOrWhiteSpace(socio.Correo) ||
                socio.Correo.Length > 254 ||
                !new EmailAddressAttribute()
                    .IsValid(socio.Correo.Trim()))
            {
                throw new ArgumentException(
                    "Introduce un correo electrónico válido");
            }
        }

    }
}
