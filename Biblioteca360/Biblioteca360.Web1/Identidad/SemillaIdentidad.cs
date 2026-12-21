using Microsoft.AspNetCore.Identity;

namespace Biblioteca360.Web1.Identidad
{
    public static class SemillaIdentidad
    {
        public static async Task CargarAsync(
            IServiceProvider servicios,
            IConfiguration configuracion)
        {
            using var scope = servicios.CreateScope();

            var gestorRoles = scope.ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();

            var gestorUsuarios = scope.ServiceProvider
                .GetRequiredService<UserManager<IdentityUser>>();

            var cuentas = new[]
            {
                (
                    Rol: "Administrador",
                    Correo: "admin@example.com",
                    Clave: "Admin"
                ),
                (
                    Rol: "Bibliotecario",
                    Correo: "biblioteca@example.com",
                    Clave: "Biblio"
                ),
                (
                    Rol: "Direccion",
                    Correo: "direccion@example.com",
                    Clave: "Direccion"
                )
            };

            foreach (var cuenta in cuentas)
            {
                // Crear el rol si no existe
                if (!await gestorRoles.RoleExistsAsync(cuenta.Rol))
                {
                    Comprobar(
                        await gestorRoles.CreateAsync(
                            new IdentityRole(cuenta.Rol))
                    );
                }

                // Buscar el usuario por correo
                var usuario = await gestorUsuarios
                    .FindByEmailAsync(cuenta.Correo);

                // Crear el usuario si no existe
                if (usuario == null)
                {
                    string? password =
                        configuracion[$"Cuentas:{cuenta.Clave}"];

                    if (string.IsNullOrWhiteSpace(password))
                    {
                        throw new InvalidOperationException(
                            $"Falta la contraseña de {cuenta.Rol}");
                    }

                    usuario = new IdentityUser
                    {
                        UserName = cuenta.Correo,
                        Email = cuenta.Correo,
                        EmailConfirmed = true
                    };

                    Comprobar(
                        await gestorUsuarios.CreateAsync(
                            usuario, password)
                    );
                }

                // Comprobar que no tiene otro rol
                var rolesActuales =
                    await gestorUsuarios.GetRolesAsync(usuario);

                if (rolesActuales.Any(r => r != cuenta.Rol))
                {
                    throw new InvalidOperationException(
                        $"El usuario {cuenta.Correo} tiene otro rol");
                }

                // Asignar el rol correspondiente
                if (!await gestorUsuarios.IsInRoleAsync(
                    usuario, cuenta.Rol))
                {
                    Comprobar(
                        await gestorUsuarios.AddToRoleAsync(
                            usuario, cuenta.Rol)
                    );
                }

                Console.WriteLine(
                    $"Cuenta preparada: {cuenta.Correo} - {cuenta.Rol}");
            }
        }

        private static void Comprobar(IdentityResult resultado)
        {
            if (!resultado.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join("; ",
                        resultado.Errors.Select(e => e.Description)));
            }
        }
    }
}
