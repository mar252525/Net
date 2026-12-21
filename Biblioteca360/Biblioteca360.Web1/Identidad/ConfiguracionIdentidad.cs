using Biblioteca360.Datos;
using Microsoft.Data.Sqlite;

namespace Biblioteca360.Web1.Identidad
{
    public class ConfiguracionIdentidad
    {
        // UBICACIÓN DE LA BASE DE SEGURIDAD

        public static string RutaIdentidad => Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),

            "Biblioteca360",

            "biblioteca-identity.db");

        // CADENA DE CONEXIÓN

        public static string Cadena()
        {
            string ruta = Path.GetFullPath(RutaIdentidad);

            string rutaBiblioteca = Path.GetFullPath(
                BibliotecaContext.RutaBaseDatos);

            // PROTEGER LA BASE DE DATOS ORIGINAL

            if (string.Equals(
                ruta,
                rutaBiblioteca,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "La base de identidad debe ser diferente " +
                    "de la base de datos de la biblioteca.");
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
