using Biblioteca360.Core;
using Biblioteca360.Datos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace Biblioteca360.Servicios
{
    public class EstadisticaServicio
    {

        // Fábrica de contextos
        private readonly IDbContextFactory<BibliotecaContext>? fabrica;

        // Constructor para Escritorio y Consola
        public EstadisticaServicio()
        {
        }

        // Constructor para ASP.NET Core
        public EstadisticaServicio(
            IDbContextFactory<BibliotecaContext> fabrica)
        {
            this.fabrica = fabrica;
        }

        // Crear el contexto según la configuración
        private BibliotecaContext CrearContexto()
        {
            if (fabrica != null)
            {
                return fabrica.CreateDbContext();
            }

            return new BibliotecaContext();
        }

        //    public ResumenBiblioteca ObtenerResumen()
        //    {
        //        using var db = new BibliotecaContext();

        //        // Total de libros registrados
        //        int total = db.Libros.Count();

        //        // Total de préstamos activos
        //        int prestados = db.Prestamos.Count(p =>
        //            p.FechaDevolucion == null);

        //        // Total de socios activos
        //        int socios = db.Socios.Count(s =>
        //            s.Activo);

        //        // Total de préstamos vencidos
        //        int vencidos = db.Prestamos.Count(p =>
        //            p.FechaDevolucion == null &&
        //            p.FechaVencimiento < DateTime.Today);

        //        // Total de libros disponibles
        //        int disponibles = total - prestados;

        //        return new ResumenBiblioteca(
        //            total,
        //            disponibles,
        //            prestados,
        //            socios,
        //            vencidos);
        //    }

        // Obtener estadísticas de la biblioteca
        public ResumenBiblioteca ObtenerResumen()
        {
            using var db = CrearContexto();

            using var tx = db.Database.BeginTransaction(
                IsolationLevel.Serializable);

            var hoy = DateTime.Today;

            // Total de libros
            int total = db.Libros.Count();

            // Libros prestados actualmente
            int prestados = db.Prestamos.Count(p =>
                p.FechaDevolucion == null);

            // Socios activos
            int socios = db.Socios.Count(s =>
                s.Activo);

            // Préstamos vencidos
            int vencidos = db.Prestamos.Count(p =>
                p.FechaDevolucion == null &&
                p.FechaVencimiento < hoy);

            // Construir el resumen
            var resumen = new ResumenBiblioteca(
                total,
                total - prestados,
                prestados,
                socios,
                vencidos);

            // Confirmar la transacción
            tx.Commit();

            return resumen;
        }

        // Modelo de estadísticas
        public record ResumenBiblioteca(
            int TotalLibros,
            int Disponibles,
            int Prestados,
            int SociosActivos,
            int Vencidos);
    }
}
