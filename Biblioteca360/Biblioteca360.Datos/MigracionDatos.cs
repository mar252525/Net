using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca360.Datos
{
    public class MigracionDatos
    {
        public static void ActualizarSocios()
        {
            using var conexion = new SqliteConnection(
                $"Data Source={BibliotecaContext.RutaBaseDatos};Mode=ReadWrite");

            conexion.Open();

            using var comando = conexion.CreateCommand();

            comando.CommandText =
                "PRAGMA table_info(Socios);";

            bool existe = false;

            using (var lector = comando.ExecuteReader())
            {
                while (lector.Read())
                {
                    if (lector.GetString(1) == "TipoSocio")
                    {
                        existe = true;
                    }
                }
            }

            if (!existe)
            {
                comando.CommandText = """
                ALTER TABLE Socios
                ADD COLUMN TipoSocio TEXT
                NOT NULL DEFAULT 'General';
                """;

                comando.ExecuteNonQuery();

                Console.WriteLine("Base de datos actualizada.");
            }
            else
            {
                Console.WriteLine("La base de datos ya está actualizada.");
            }
        }
    }
}
