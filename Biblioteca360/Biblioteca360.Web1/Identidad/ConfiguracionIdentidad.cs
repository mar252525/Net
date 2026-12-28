using Biblioteca360.Datos;
using Microsoft.Data.Sqlite;

namespace Biblioteca360.Web1.Identidad
{
    public class ConfiguracionIdentidad
    {
        // UBICACIÓN DE LA BASE DE SEGURIDAD

        //public static string RutaIdentidad => Path.Combine(
        //    Environment.GetFolderPath(
        //        Environment.SpecialFolder.LocalApplicationData),

        //    "Biblioteca360",

        //    "biblioteca-identity.db");

        public static string RutaIdentidad
        {
            get
            {
                var ruta = Environment.GetEnvironmentVariable(
                    "Biblioteca__RutaIdentidad");

                if (!string.IsNullOrWhiteSpace(ruta))
                {
                    return Path.GetFullPath(ruta);
                }

                return Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.LocalApplicationData),
                    "Biblioteca360",
                    "biblioteca-identity.db");
            }
        }

        // CADENA DE CONEXIÓN

        public static string Cadena()
        {
            string ruta = Path.GetFullPath(RutaIdentidad);

            string rutaBiblioteca = Path.GetFullPath(
                BibliotecaContext.RutaBaseDatos);

            // PROTEGER LA BASE DE DATOS ORIGINAL

            //if (string.Equals(
            //    ruta,
            //    rutaBiblioteca,
            //    StringComparison.OrdinalIgnoreCase))
            //{
            //    throw new InvalidOperationException(
            //        "La base de identidad debe ser diferente " +
            //        "de la base de datos de la biblioteca.");
            //}

            var comparacion = OperatingSystem.IsWindows()
                ? StringComparison.OrdinalIgnoreCase
                : StringComparison.Ordinal;

            if (string.Equals(
                ruta, rutaBiblioteca, comparacion))
            {
                throw new InvalidOperationException(
                    "Las bases de datos deben ser diferentes");
            }

            // CREAR CARPETA SI NO EXISTE

            Directory.CreateDirectory(
                Path.GetDirectoryName(ruta)!);

            // GENERAR CONEXIÓN SQLITE

            return new SqliteConnectionStringBuilder
            {
                DataSource = ruta,
                ForeignKeys = true
            }
            .ToString();
        }
    }
}
