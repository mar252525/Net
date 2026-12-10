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
    public class SocioServicio
    {
        public List<Socio> ObtenerActivos()
        {
            using var db = new BibliotecaContext();
            return db.Socios.AsNoTracking().Where(s => s.Activo)
                .OrderBy(s => s.Nombre).ToList();
        }
        public void Registrar(Socio socio)
        {
            if (string.IsNullOrWhiteSpace(socio.Nombre))
                throw new ArgumentException("El nombre es obligatorio");
            using var db = new BibliotecaContext();
            db.Socios.Add(socio);
            db.SaveChanges();
        }

    }
}
