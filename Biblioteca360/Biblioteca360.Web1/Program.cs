using Biblioteca360.Datos;
using Biblioteca360.Servicios;
using Biblioteca360.Web1.Identidad;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

// ====================================
// CONFIGURACIÓN DE MVC
// ====================================

builder.Services.AddControllersWithViews(opciones =>
{
    opciones.Filters.Add(
        new AutoValidateAntiforgeryTokenAttribute());
});

// Configurar autorización
builder.Services.AddAuthorization(opciones =>
{
    opciones.FallbackPolicy =
        new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .Build();
});


// ====================================
// SERVICIOS EXISTENTES DE BIBLIOTECA360
// ====================================

// Registrar servicio de libros
builder.Services.AddScoped<LibroServicio>(
    _ => new LibroServicio());

builder.Services.AddScoped<SocioServicio>(
    _ => new SocioServicio());

builder.Services.AddScoped<PrestamoServicio>(
    _ => new PrestamoServicio());

builder.Services.AddScoped<EstadisticaServicio>(
    _ => new EstadisticaServicio());

// ====================================
// CONTEXTO DE IDENTIDAD
// ====================================

builder.Services.AddDbContext<IdentidadContext>(opciones =>
{
    opciones.UseSqlite(
        ConfiguracionIdentidad.Cadena());
});

// ====================================
// CONFIGURACIÓN DE IDENTITY
// ====================================

builder.Services.AddIdentity<IdentityUser, IdentityRole>(
    opciones =>
    {
        // Usuario

        opciones.User.RequireUniqueEmail = true;

        // Contraseña

        opciones.Password.RequiredLength = 12;

        opciones.Password.RequireDigit = true;

        opciones.Password.RequireLowercase = true;

        opciones.Password.RequireUppercase = true;

        opciones.Password.RequireNonAlphanumeric = true;

        // Confirmación

        opciones.SignIn.RequireConfirmedAccount = true;

        // Bloqueo

        opciones.Lockout.AllowedForNewUsers = true;

        opciones.Lockout.MaxFailedAccessAttempts = 5;

        opciones.Lockout.DefaultLockoutTimeSpan =
            TimeSpan.FromMinutes(5);
    })

    .AddEntityFrameworkStores<IdentidadContext>()

    .AddDefaultTokenProviders();

// ====================================
// CONFIGURACIÓN DE LA COOKIE
// ====================================

builder.Services.ConfigureApplicationCookie(opciones =>
{
    opciones.Cookie.Name = ".Biblioteca360.Identity";

    opciones.LoginPath = "/Cuenta/Entrar";

    opciones.AccessDeniedPath = "/Cuenta/Denegado";

    opciones.Cookie.HttpOnly = true;

    opciones.Cookie.SecurePolicy =
        CookieSecurePolicy.Always;

    opciones.Cookie.SameSite = SameSiteMode.Lax;

    opciones.ExpireTimeSpan =
        TimeSpan.FromHours(2);
});

var app = builder.Build();

// Inicialización de usuarios y roles
if (app.Configuration.GetValue<bool>("SemillaIdentidad"))
{
    if (!app.Environment.IsDevelopment())
    {
        throw new InvalidOperationException(
            "La inicialización solo está permitida en desarrollo");
    }

    await SemillaIdentidad.CargarAsync(
        app.Services,
        app.Configuration);

    return;
}

// CONSERVAR LA BASE DE DATOS EXISTENTE
// Comprobar la base de datos existente
if (!File.Exists(BibliotecaContext.RutaBaseDatos))
{
    throw new FileNotFoundException(
        "No se encuentra la base de datos Biblioteca360");
}

// Configurar entorno Http


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

// SEGURIDAD

app.UseAuthentication();
app.UseAuthorization();

// Configurar rutas
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
