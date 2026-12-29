using Microsoft.Data.SqlClient;

namespace Biblioteca360.Web1
{
    public class ConfiguracionSql
    {
        public static string Cadena()
        {
            var clave = Environment.GetEnvironmentVariable(
                "BIBLIO_SQL_PASSWORD");

            if (string.IsNullOrWhiteSpace(clave))
            {
                throw new InvalidOperationException(
                    "Falta la contraseña BIBLIO_SQL_PASSWORD");
            }

            return new SqlConnectionStringBuilder
            {
                DataSource =
                    Environment.GetEnvironmentVariable(
                        "BIBLIO_SQL_HOST")
                    ?? "127.0.0.1,14330",

                InitialCatalog = "Biblioteca360Cloud",

                UserID =
                    Environment.GetEnvironmentVariable(
                        "BIBLIO_SQL_USER")
                    ?? "biblioteca_app",

                Password = clave,

                Encrypt = true,

                TrustServerCertificate = true

            }.ConnectionString;
        }
    }
}
