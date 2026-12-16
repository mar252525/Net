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
    public class PrestamoServicio
    {
        public void Prestar(int libroId, int socioId)
        {
            using var db = new BibliotecaContext();
            using var transaccion = db.Database.BeginTransaction();
            var socio = db.Socios.Find(socioId);
            if (socio == null || !socio.Activo)
                throw new InvalidOperationException("Socio inexistente o inactivo");
            if (db.Libros.Find(libroId) == null)
                throw new InvalidOperationException("El libro no existe");
            bool ocupado = db.Prestamos.Any(p =>
                p.LibroId == libroId && p.FechaDevolucion == null);
            if (ocupado)
                throw new InvalidOperationException("El libro ya está prestado");
            int activos = db.Prestamos.Count(p =>
                p.SocioId == socioId && p.FechaDevolucion == null);
            if (activos >= ReglasPrestamo.MaximoPrestamos)
                throw new InvalidOperationException("El socio ha alcanzado el límite");
            db.Prestamos.Add(new Prestamo
            {
                LibroId = libroId,
                SocioId = socioId,
                FechaPrestamo = DateTime.Today,
                FechaVencimiento = DateTime.Today.AddDays(ReglasPrestamo.DiasPrestamo)
            });
            db.SaveChanges();
            transaccion.Commit();
        }
        public decimal Devolver(int prestamoId)
        {
            using var db = new BibliotecaContext();
            var prestamo = db.Prestamos.Find(prestamoId)
                ?? throw new InvalidOperationException("Préstamo inexistente");
            if (prestamo.FechaDevolucion != null)
                throw new InvalidOperationException("El libro ya fue devuelto");
            prestamo.FechaDevolucion = DateTime.Today;
            decimal multa = ReglasPrestamo.CalcularMulta(
                prestamo.FechaVencimiento, prestamo.FechaDevolucion.Value);
            db.SaveChanges();
            return multa;
        }
        public List<Prestamo> ObtenerActivos()
        {
            using var db = new BibliotecaContext();
            return db.Prestamos.AsNoTracking().Include(p => p.Libro)
                .Include(p => p.Socio).Where(p => p.FechaDevolucion == null)
                .ToList();
        }

    }
}
