using Biblioteca360.Datos;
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
            int total = db.Libros.Count();
            int prestados = db.Prestamos.Count(p => p.FechaDevolucion == null);
            int socios = db.Socios.Count(s => s.Activo);
            int vencidos = db.Prestamos.Count(p => p.FechaDevolucion == null
                && p.FechaVencimiento < DateTime.Today);
            return new ResumenBiblioteca(total, total - prestados,
                prestados, socios, vencidos);
        }
        public record ResumenBiblioteca(int TotalLibros, int Disponibles,
        int Prestados, int SociosActivos, int Vencidos);


    }
}
