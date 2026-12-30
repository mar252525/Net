using Biblioteca360.Core;
using Biblioteca360.Datos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Data;

namespace Biblioteca360.Web1
{
    public class SemillaCloud
    {
        public static void Cargar(IServiceProvider servicios)
        {
            // Crear un alcance de servicios
            using var alcance = servicios.CreateScope();

            // Obtener la fábrica de contextos
            var fabrica = alcance.ServiceProvider
                .GetRequiredService<
                    IDbContextFactory<BibliotecaContext>>();

            // Crear el contexto configurado
            using var db = fabrica.CreateDbContext();

            // Comprobar que estamos utilizando SQL Server
            if (!db.Database.IsSqlServer())
            {
                throw new InvalidOperationException(
                    "La semilla Cloud requiere SQL Server");
            }

            // Comprobar el nombre de la base de datos
            if (db.Database.GetDbConnection().Database
                != "Biblioteca360Cloud")
            {
                throw new InvalidOperationException(
                    "La base de datos no es Biblioteca360Cloud");
            }

            using var transaccion =
                db.Database.BeginTransaction(
                    IsolationLevel.Serializable);

            // Cargar libros si la tabla está vacía
            if (!db.Libros.Any())
            {
                db.Libros.AddRange(

                    new Libro
                    {
                        Titulo = "El Quijote",
                        Autor = "Miguel de Cervantes",
                        Genero = "Clásico",
                        Anio = 1605
                    },

                    new Libro
                    {
                        Titulo = "Patria",
                        Autor = "Fernando Aramburu",
                        Genero = "Novela",
                        Anio = 2016
                    },

                    new Libro
                    {
                        Titulo = "Reina Roja",
                        Autor = "Juan Gómez-Jurado",
                        Genero = "Suspense",
                        Anio = 2018
                    }
                );

                Console.WriteLine(
                    "Libros de ejemplo preparados.");
            }

            // Cargar socios si la tabla está vacía
            if (!db.Socios.Any())
            {
                db.Socios.AddRange(

                    new Socio
                    {
                        Nombre = "María García",
                        Correo = "maria@example.com",
                        Activo = true
                    },

                    new Socio
                    {
                        Nombre = "Carlos López",
                        Correo = "carlos@example.com",
                        Activo = true
                    }
                );

                Console.WriteLine(
                    "Socios de ejemplo preparados.");
            }

            // Guardar los registros
            db.SaveChanges();

            // Confirmar la transacción
            transaccion.Commit();

            Console.WriteLine(
                "Datos iniciales de SQL Server cargados correctamente.");
        }
    }
}
