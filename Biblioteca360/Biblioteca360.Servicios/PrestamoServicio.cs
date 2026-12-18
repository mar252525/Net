using Biblioteca360.Core;
using Biblioteca360.Datos;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca360.Servicios
{
    public class PrestamoServicio
    {
        // REGISTRAR UN PRÉSTAMO

        public void Prestar(int libroId, int socioId)
        {
            using var db = new BibliotecaContext();

            using var transaccion =
                db.Database.BeginTransaction();

            // Comprobar que el socio existe y está activo
            var socio = db.Socios.Find(socioId);

            if (socio == null || !socio.Activo)
            {
                throw new InvalidOperationException(
                    "Socio inexistente o inactivo");
            }

            // Comprobar que el libro existe
            if (db.Libros.Find(libroId) == null)
            {
                throw new InvalidOperationException(
                    "El libro no existe");
            }

            // Comprobar si el libro ya está prestado
            bool ocupado = db.Prestamos.Any(p =>
                p.LibroId == libroId &&
                p.FechaDevolucion == null);

            if (ocupado)
            {
                throw new InvalidOperationException(
                    "El libro ya está prestado");
            }

            // Contar los préstamos activos del socio
            int activos = db.Prestamos.Count(p =>
                p.SocioId == socioId &&
                p.FechaDevolucion == null);

            if (activos >= ReglasPrestamo.MaximoPrestamos)
            {
                throw new InvalidOperationException(
                    "El socio ha alcanzado el límite de préstamos");
            }

            // Crear el préstamo
            var prestamo = new Prestamo
            {
                LibroId = libroId,
                SocioId = socioId,
                FechaPrestamo = DateTime.Today,

                FechaVencimiento = DateTime.Today.AddDays(
                    ReglasPrestamo.DiasPrestamo)
            };

            db.Prestamos.Add(prestamo);

            db.SaveChanges();

            transaccion.Commit();
        }

        // OBTENER PRÉSTAMOS ACTIVOS

        public List<Prestamo> ObtenerActivos()
        {
            using var db = new BibliotecaContext();

            return db.Prestamos.AsNoTracking()
                .Include(p => p.Libro)
                .Include(p => p.Socio)
                .Where(p => p.FechaDevolucion == null)
                .OrderBy(p => p.FechaVencimiento)
                .ToList();
        }

        // OBTENER HISTORIAL DE PRÉSTAMOS

        public List<Prestamo> ObtenerHistorial()
        {
            using var db = new BibliotecaContext();

            return db.Prestamos.AsNoTracking()
                .Include(p => p.Libro)
                .Include(p => p.Socio)
                .OrderByDescending(p => p.FechaPrestamo)
                .ThenByDescending(p => p.Id)
                .ToList();
        }

        // REGISTRAR UNA DEVOLUCIÓN

        public decimal Devolver(int prestamoId)
        {
            using var db = new BibliotecaContext();

            using var transaccion =
                db.Database.BeginTransaction();

            var prestamo = db.Prestamos
                .Include(p => p.Socio)
                .SingleOrDefault(p => p.Id == prestamoId)
                ?? throw new InvalidOperationException(
                    "Préstamo inexistente");

            // Evitar devolver dos veces el mismo libro
            if (prestamo.FechaDevolucion != null)
            {
                throw new InvalidOperationException(
                    "El libro ya fue devuelto");
            }

            DateTime hoy = DateTime.Today;

            // Calcular los días de retraso
            int diasRetraso = Math.Max(0,
                (hoy - prestamo.FechaVencimiento.Date).Days);

            // Calcular la multa según el tipo de socio
            decimal multa =
                prestamo.Socio.CalcularMulta(diasRetraso);

            // Registrar la devolución
            prestamo.FechaDevolucion = hoy;

            db.SaveChanges();

            transaccion.Commit();

            return multa;
        }
    }
}