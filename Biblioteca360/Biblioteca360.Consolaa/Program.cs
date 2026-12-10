using Biblioteca360.Servicios;
using Biblioteca360.Datos;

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


