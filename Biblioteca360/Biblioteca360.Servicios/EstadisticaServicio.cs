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
    public class EstadisticaServicio
    {
        public ResumenBiblioteca ObtenerResumen()
        {
            using var db = new BibliotecaContext();

            // Total de libros registrados
            int total = db.Libros.Count();

            // Total de préstamos activos
            int prestados = db.Prestamos.Count(p =>
                p.FechaDevolucion == null);

            // Total de socios activos
            int socios = db.Socios.Count(s =>
                s.Activo);

            // Total de préstamos vencidos
            int vencidos = db.Prestamos.Count(p =>
                p.FechaDevolucion == null &&
                p.FechaVencimiento < DateTime.Today);

            // Total de libros disponibles
            int disponibles = total - prestados;

            return new ResumenBiblioteca(
                total,
                disponibles,
                prestados,
                socios,
                vencidos);
        }

        public record ResumenBiblioteca(
            int TotalLibros,
            int Disponibles,
            int Prestados,
            int SociosActivos,
            int Vencidos);
    }
}
