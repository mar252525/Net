
// Configurar la consola para mostrar las tildes
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== BIBLIOTECA MUNICIPAL ===");

// Solicitar los datos del préstamo
Console.Write("Nombre del socio: ");
string? nombre = Console.ReadLine();

Console.Write("Título del libro: ");
string? libro = Console.ReadLine();

// Calcular las fechas del préstamo
DateTime fechaPrestamo = DateTime.Now;
DateTime fechaDevolucion = fechaPrestamo.AddDays(15);

// Mostrar el tique de préstamo
Console.WriteLine();
Console.WriteLine("------ TIQUE DE PRÉSTAMO ------");
Console.WriteLine($"Socio: {nombre}");
Console.WriteLine($"Libro: {libro}");
Console.WriteLine($"Fecha de préstamo: {fechaPrestamo:dd/MM/yyyy}");
Console.WriteLine($"Fecha de devolución: {fechaDevolucion:dd/MM/yyyy}");
Console.WriteLine("-------------------------------");
Console.WriteLine("¡Gracias por usar la biblioteca!");

