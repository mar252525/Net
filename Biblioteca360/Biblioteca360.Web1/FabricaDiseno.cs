using Biblioteca360.Datos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Biblioteca360.Web1
{
    public class FabricaDiseno :
         IDesignTimeDbContextFactory<BibliotecaContext>
    {
        public BibliotecaContext CreateDbContext(
            string[] args)
        {
            var opciones =
                new DbContextOptionsBuilder<BibliotecaContext>();

            opciones.UseSqlServer(
                ConfiguracionSql.Cadena());

            return new BibliotecaContext(
                opciones.Options);
        }
    }
}
