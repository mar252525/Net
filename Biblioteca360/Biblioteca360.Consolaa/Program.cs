using Biblioteca360.Core;
using Biblioteca360.Datos;
using Biblioteca360.Servicios;

var servicio = new LibroServicio();

servicio.Inicializar();

Console.WriteLine("=== BIBLIOTECA360 ===");

Console.WriteLine("Ubicación de la base de datos:");
Console.WriteLine(BibliotecaContext.RutaBaseDatos);

Console.WriteLine();

foreach (var libro in servicio.ObtenerTodos())
{
    Console.WriteLine(
        $"{libro.Id} | {libro.Titulo} | {libro.Autor}");
}

Console.WriteLine();

Console.WriteLine(
    File.Exists(BibliotecaContext.RutaBaseDatos)
        ? "La base de datos existe correctamente"
        : "No se encontró la base de datos");

Console.ReadKey();


Console.WriteLine("\n=== PRUEBA DE PRESTAMOS ===");

var socios = new SocioServicio().ObtenerActivos();
var libres = servicio.ObtenerDisponibles();
var prestamos = new PrestamoServicio();

if (socios.Count > 0 && libres.Count > 0)
{
    prestamos.Prestar(libres[0].Id, socios[0].Id);

    var activo = prestamos.ObtenerActivos()
        .Single(p => p.LibroId == libres[0].Id);

    Console.WriteLine(
        $"Préstamo: {activo.Id} / {activo.Libro.Titulo}");

    Console.WriteLine(
        $"Multa: {prestamos.Devolver(activo.Id):F2} euros");
}

// Una Forma 
//Console.WriteLine("\n=== ESTADISTICAS ===");

//Console.WriteLine(
//    new EstadisticaServicio().ObtenerResumen());


//Otra Forma
var resumen = new EstadisticaServicio().ObtenerResumen();

Console.WriteLine($"Total libros: {resumen.TotalLibros}");
Console.WriteLine($"Disponibles: {resumen.Disponibles}");
Console.WriteLine($"Prestados: {resumen.Prestados}");
Console.WriteLine($"Socios activos: {resumen.SociosActivos}");
Console.WriteLine($"Vencidos: {resumen.Vencidos}");

