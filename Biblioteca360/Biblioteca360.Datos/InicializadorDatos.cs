using Biblioteca360.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca360.Datos
{
    public static class InicializadorDatos
    {
        public static void Inicializar()
        {
            using var db = new BibliotecaContext();

            db.Database.EnsureCreated();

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
                    });
            }

            if (!db.Socios.Any())
            {
                db.Socios.AddRange(
                    new Socio
                    {
                        Nombre = "María García",
                        Correo = "maria@example.com"
                    },
                    new Socio
                    {
                        Nombre = "Carlos López",
                        Correo = "carlos@example.com"
                    });
            }

            db.SaveChanges();
        }

    }
}
