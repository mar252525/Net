using Biblioteca360.Datos;
using Biblioteca360.Servicios;
using Biblioteca360.Web1;
using Biblioteca360.Web1.Identidad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Azure.Storage.Blobs;
using Biblioteca360.Web1.Servicios;

var builder = WebApplication.CreateBuilder(args);

// ====================================
// CONFIGURACIÓN DE MVC
// ====================================

builder.Services.AddControllersWithViews(opciones =>
{
    opciones.Filters.Add(
        new AutoValidateAntiforgeryTokenAttribute());
});

// ====================================
// AUTORIZACIÓN GLOBAL
// ====================================
builder.Services.AddAuthorization(opciones =>
{
    opciones.FallbackPolicy =
        new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .Build();
});

// ====================================
// BASE DE DATOS DE NEGOCIO - SQL SERVER
// ====================================

builder.Services.AddDbContextFactory<BibliotecaContext>(
    opciones =>
    {
        opciones.UseSqlServer(
            ConfiguracionSql.Cadena());
    });

// ====================================
// SERVICIOS EXISTENTES DE BIBLIOTECA360
// ====================================

// Registrar servicio de libros
//builder.Services.AddScoped<LibroServicio>(
//    _ => new LibroServicio());

//builder.Services.AddScoped<SocioServicio>(
//    _ => new SocioServicio());

//builder.Services.AddScoped<PrestamoServicio>(
//    _ => new PrestamoServicio());

//builder.Services.AddScoped<EstadisticaServicio>(
//    _ => new EstadisticaServicio());
builder.Services.AddScoped<LibroServicio>();

builder.Services.AddScoped<SocioServicio>();

builder.Services.AddScoped<PrestamoServicio>();

builder.Services.AddScoped<EstadisticaServicio>();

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

        // Confirmación de Cuenta

        opciones.SignIn.RequireConfirmedAccount = true;

        // Bloqueo de  Cuenta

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

    // NUEVO: USUARIO NO AUTENTICADO

    opciones.Events.OnRedirectToLogin = contexto =>
    {
        if (contexto.Request.Path.StartsWithSegments("/api"))
        {
            contexto.Response.StatusCode =
                StatusCodes.Status401Unauthorized;
        }
        else
        {
            contexto.Response.Redirect(
                contexto.RedirectUri);
        }

        return Task.CompletedTask;
    };

    // NUEVO: USUARIO SIN PERMISOS

    opciones.Events.OnRedirectToAccessDenied = contexto =>
    {
        if (contexto.Request.Path.StartsWithSegments("/api"))
        {
            contexto.Response.StatusCode =
                StatusCodes.Status403Forbidden;
        }
        else
        {
            contexto.Response.Redirect(
                contexto.RedirectUri);
        }

        return Task.CompletedTask;
    };
});


// ====================================
// NUEVO: CONFIGURACIÓN DE SWAGGER
// ====================================

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(opciones =>
{
    opciones.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Biblioteca360 API",

        Version = "v1",

        Description = "API REST de Biblioteca360"
    });

    // Mostrar únicamente los controladores API

    opciones.DocInclusionPredicate(
        (nombreDocumento, descripcionApi) =>
            descripcionApi.GroupName == nombreDocumento);
});

// Persistencia de claves de seguridad en Docker

var rutaClaves = Environment.GetEnvironmentVariable(
    "Biblioteca__RutaClaves");

if (!string.IsNullOrWhiteSpace(rutaClaves))
{
    builder.Services.AddDataProtection()
        .PersistKeysToFileSystem(
            new DirectoryInfo(rutaClaves))
        .SetApplicationName("Biblioteca360Web");
}

if (!string.IsNullOrWhiteSpace(
    Environment.GetEnvironmentVariable(
        "Biblioteca__RutaIdentidad"))
    && !File.Exists(ConfiguracionIdentidad.RutaIdentidad))
{
    throw new FileNotFoundException(
        "No se encuentra la base de datos de Identity");
}

// =====================================
// CONFIGURACIÓN DE AZURE BLOB / AZURITE
// =====================================

builder.Services.AddSingleton<BlobContainerClient>(
    sp =>
    {
        var cadena = Environment.GetEnvironmentVariable(
            "BIBLIO_BLOB");

        if (string.IsNullOrWhiteSpace(cadena))
        {
            throw new InvalidOperationException(
                "Falta la variable BIBLIO_BLOB");
        }

        return new BlobContainerClient(
            cadena,
            "informes");
    });

// Registrar el servicio de informes

builder.Services.AddScoped<InformeBlobServicio>();

var app = builder.Build();

// =====================================
// CARGAR DATOS INICIALES DE SQL SERVER
// =====================================

if (app.Configuration.GetValue<bool>("Semilla"))
{
    if (!app.Environment.IsDevelopment())
    {
        throw new InvalidOperationException(
            "La carga de datos solo está permitida en desarrollo");
    }

    SemillaCloud.Cargar(app.Services);

    return;
}

// ====================================
// INICIALIZACIÓN DE USUARIOS Y ROLES
// ====================================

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

// ====================================
// CONSERVAR LA BASE DE DATOS ORIGINAL
// ====================================
if (!File.Exists(BibliotecaContext.RutaBaseDatos))
{
    throw new FileNotFoundException(
        "No se encuentra la base de datos Biblioteca360");
}

// ====================================
// Mantener la comprobación de Identity
// ====================================

if (!File.Exists(
        ConfiguracionIdentidad.RutaIdentidad))
{
    throw new FileNotFoundException(
        "No se encuentra la base de datos de Identity");
}

// ====================================
// CONFIGURACIÓN DEL ENTORNO
// ====================================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// ====================================
// NUEVO: ACTIVAR SWAGGER
// ====================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(opciones =>
    {
        opciones.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "Biblioteca360 API v1");
    });
}

app.UseStaticFiles();

// ====================================
// SEGURIDAD
// ====================================
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// ====================================
// NUEVO: RUTAS DE LA API
// ====================================
app.MapControllers();

// ====================================
// RUTAS EXISTENTES DE MVC
// ====================================
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
