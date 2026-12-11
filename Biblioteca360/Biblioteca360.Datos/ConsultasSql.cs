using Biblioteca360.Core;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca360.Datos
{
    public class ConsultasSql
    {
        public List<Libro> BuscarPorAutor(string autor)
        {
            var resultado = new List<Libro>();

            using var conexion = new SqliteConnection(
                $"Data Source={BibliotecaContext.RutaBaseDatos}");

            conexion.Open();

            using var comando = conexion.CreateCommand();

            comando.CommandText = """
            SELECT Id, Titulo, Autor, Genero, Anio
            FROM Libros WHERE instr(Autor, $autor) > 0
            """;

            comando.Parameters.AddWithValue("$autor", autor);

            using var lector = comando.ExecuteReader();

            while (lector.Read())
            {
                resultado.Add(new Libro
                {
                    Id = lector.GetInt32(0),
                    Titulo = lector.GetString(1),
                    Autor = lector.GetString(2),
                    Genero = lector.GetString(3),
                    Anio = lector.GetInt32(4)
                });
            }

            return resultado;
        }
    }
}
