using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Biblioteca360.Web1.Identidad
{
    public class FabricaIdentidad : IDesignTimeDbContextFactory<IdentidadContext>
    {
        public IdentidadContext CreateDbContext(string[] args)
        {
            var opciones =
                new DbContextOptionsBuilder<IdentidadContext>()

                    .UseSqlite(
                        ConfiguracionIdentidad.Cadena())

                    .Options;

            return new IdentidadContext(opciones);
        }
    }
}
