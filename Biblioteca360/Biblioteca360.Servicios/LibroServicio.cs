using Biblioteca360.Core;
using Biblioteca360.Datos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca360.Servicios
{
    public class LibroServicio
    {
        // Inicializar la base de datos
        public void Inicializar()
        {
            InicializadorDatos.Inicializar();
        }

        // Obtener todos los libros
        public List<Libro> ObtenerTodos()
        {
            using var db = new BibliotecaContext();

            return db.Libros.AsNoTracking()
                .OrderBy(l => l.Titulo)
                .ToList();
        }

        // Buscar por título o autor
        public List<Libro> Buscar(string texto)
        {
            // Si el buscador está vacío, mostrar todos los libros
            if (string.IsNullOrWhiteSpace(texto))
            {
                return ObtenerTodos();
            }

            // Eliminar espacios y convertir a minúsculas
            texto = texto.Trim().ToLowerInvariant();

            using var db = new BibliotecaContext();

            return db.Libros.AsNoTracking()
                .Where(l => l.Titulo.ToLower().Contains(texto)
                         || l.Autor.ToLower().Contains(texto))
                .OrderBy(l => l.Titulo)
                .ToList();
        }

        // Obtener libros disponibles
        public List<Libro> ObtenerDisponibles()
        {
            using var db = new BibliotecaContext();

            return db.Libros.AsNoTracking()
                .Where(l => !db.Prestamos.Any(p =>
                    p.LibroId == l.Id &&
                    p.FechaDevolucion == null))
                .OrderBy(l => l.Titulo)
                .ToList();
        }

        // Agregar un libro
        public void Agregar(Libro libro)
        {
            Validar(libro);

            using var db = new BibliotecaContext();

            db.Libros.Add(libro);
            db.SaveChanges();
        }

        // Actualizar un libro
        public void Actualizar(Libro libro)
        {
            Validar(libro);

            using var db = new BibliotecaContext();

            var existente = db.Libros.Find(libro.Id)
                ?? throw new InvalidOperationException(
                    "El libro no existe");

            existente.Titulo = libro.Titulo.Trim();
            existente.Autor = libro.Autor.Trim();
            existente.Genero = libro.Genero;
            existente.Anio = libro.Anio;

            db.SaveChanges();
        }

        // Eliminar un libro
        public void Eliminar(int id)
        {
            using var db = new BibliotecaContext();

            if (db.Prestamos.Any(p => p.LibroId == id))
            {
                throw new InvalidOperationException(
                    "El libro tiene historial");
            }

            var libro = db.Libros.Find(id)
                ?? throw new InvalidOperationException(
                    "El libro no existe");

            db.Libros.Remove(libro);
            db.SaveChanges();
        }

        // Validar los datos del libro
        private static void Validar(Libro libro)
        {
            if (string.IsNullOrWhiteSpace(libro.Titulo) ||
                string.IsNullOrWhiteSpace(libro.Autor))
            {
                throw new ArgumentException(
                    "Título y autor son obligatorios");
            }
        }
    }
}
