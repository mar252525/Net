using Biblioteca360.Servicios;
using Biblioteca360.Datos;

var builder = WebApplication.CreateBuilder(args);

// Configurar MVC
builder.Services.AddControllersWithViews();

// Configurar autorización
builder.Services.AddAuthorization();

// Registrar servicio de libros
builder.Services.AddScoped<LibroServicio>(
    _ => new LibroServicio());

builder.Services.AddScoped<SocioServicio>(
    _ => new SocioServicio());

builder.Services.AddScoped<PrestamoServicio>(
    _ => new PrestamoServicio());

builder.Services.AddScoped<EstadisticaServicio>(
    _ => new EstadisticaServicio());

var app = builder.Build();

// Comprobar la base de datos existente
if (!File.Exists(BibliotecaContext.RutaBaseDatos))
{
    throw new FileNotFoundException(
        "No se encuentra la base de datos Biblioteca360");
}

// Configurar entorno
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Configurar rutas
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
