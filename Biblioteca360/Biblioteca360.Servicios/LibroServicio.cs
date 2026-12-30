using Biblioteca360.Core;
using Biblioteca360.Datos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Biblioteca360.Servicios
{
    public class LibroServicio
    {

        private readonly IDbContextFactory<BibliotecaContext>? fabrica;

        // Constructor para la aplicación de escritorio
        public LibroServicio()
        {
        }

        // Constructor para la aplicación web
        public LibroServicio(
            IDbContextFactory<BibliotecaContext> fabrica)
        {
            this.fabrica = fabrica;
        }

        // Método encargado de crear el contexto
        private BibliotecaContext CrearContexto()
        {
            return fabrica?.CreateDbContext()
                ?? new BibliotecaContext();
        }
        // INICIALIZAR BASE DE DATOS
        // Para la aplicación de escritorio y consola

        public void Inicializar()
        {
            InicializadorDatos.Inicializar();
        }

        // OBTENER TODOS LOS LIBROS

        public List<Libro> ObtenerTodos()
        {
            //using var db = new BibliotecaContext();
            using var db = CrearContexto();

            return db.Libros.AsNoTracking()
                .OrderBy(l => l.Titulo)
                .ToList();
        }

        // OBTENER UN LIBRO POR ID

        public Libro? Obtener(int id)
        {
            //using var db = new BibliotecaContext();
            using var db = CrearContexto();

            return db.Libros.AsNoTracking()
                .SingleOrDefault(l => l.Id == id);
        }

        // BUSCAR POR TÍTULO O AUTOR

        public List<Libro> Buscar(string? texto)
        {
            var libros = ObtenerTodos();

            // Si el buscador está vacío, devolver todos

            if (string.IsNullOrWhiteSpace(texto))
            {
                return libros;
            }

            // Eliminar espacios

            texto = texto.Trim();

            // Buscar sin distinguir mayúsculas y minúsculas

            return libros.Where(l =>
                l.Titulo.Contains(
                    texto, 
                    StringComparison.OrdinalIgnoreCase)
                ||
                l.Autor.Contains(
                    texto, 
                    StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // OBTENER LIBROS DISPONIBLES

        public List<Libro> ObtenerDisponibles()
        {
            //using var db = new BibliotecaContext();
            using var db = CrearContexto();

            return db.Libros.AsNoTracking()
                .Where(l => !db.Prestamos.Any(p =>
                    p.LibroId == l.Id &&
                    p.FechaDevolucion == null))
                .OrderBy(l => l.Titulo)
                .ToList();
        }

        // AGREGAR UN LIBRO

        public void Agregar(Libro libro)
        {
            Validar(libro);

            //using var db = new BibliotecaContext();
            using var db = CrearContexto();

            libro.Titulo = libro.Titulo.Trim();
            libro.Autor = libro.Autor.Trim();

            db.Libros.Add(libro);

            db.SaveChanges();
        }

        // ACTUALIZAR UN LIBRO

        public void Actualizar(Libro libro)
        {
            Validar(libro);

            //using var db = new BibliotecaContext();
            using var db = CrearContexto();

            var existente = db.Libros.Find(libro.Id)
                ?? throw new InvalidOperationException(
                    "El libro no existe");

            existente.Titulo = libro.Titulo.Trim();
            existente.Autor = libro.Autor.Trim();
            existente.Genero = libro.Genero;
            existente.Anio = libro.Anio;

            db.SaveChanges();
        }

        // ELIMINAR UN LIBRO

        public void Eliminar(int id)
        {
            //using var db = new BibliotecaContext();
            using var db = CrearContexto();

            // Comprobar si tiene historial de préstamos

            if (db.Prestamos.Any(p => p.LibroId == id))
            {
                throw new InvalidOperationException(
                    "El libro tiene historial");
            }

            // Buscar el libro

            var libro = db.Libros.Find(id)
                ?? throw new InvalidOperationException(
                    "El libro no existe");

            db.Libros.Remove(libro);

            db.SaveChanges();
        }

        // VALIDAR LOS DATOS DEL LIBRO

        private static void Validar(Libro libro)
        {
            if (string.IsNullOrWhiteSpace(libro.Titulo) ||
                string.IsNullOrWhiteSpace(libro.Autor))
            {
                throw new ArgumentException(
                    "Título y autor son obligatorios");
            }
        }

        // Modelo de datos para el informe del catálogo

        public record FilaInforme(
            int Id,
            string Titulo,
            string Autor,
            string Genero,
            int Anio,
            bool Disponible
        );

        // Obtener el catálogo para el informe JSON

        public List<FilaInforme> ObtenerCatalogoInforme()
        {
            using var db = CrearContexto();

            return db.Libros
                .AsNoTracking()
                .OrderBy(l => l.Titulo)
                .ThenBy(l => l.Id)
                .Select(l => new FilaInforme(
                    l.Id,
                    l.Titulo,
                    l.Autor,
                    l.Genero,
                    l.Anio,

                    !db.Prestamos.Any(p =>
                        p.LibroId == l.Id &&
                        p.FechaDevolucion == null)
                ))
                .ToList();
        }
    }
}
