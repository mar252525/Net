using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca360.Web1.Identidad
{
    public class IdentidadContext : IdentityDbContext
    {
        public IdentidadContext(
            DbContextOptions<IdentidadContext> opciones)
            : base(opciones)
        {
        }
    }
}
