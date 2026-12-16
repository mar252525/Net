
// Configurar la consola para mostrar las tildes
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== BIBLIOTECA MUNICIPAL ===");

// Solicitar los datos del socio
Console.Write("Tu nombre: ");
string? nombre = Console.ReadLine();

Console.Write("Tu libro favorito: ");
string? libro = Console.ReadLine();

Console.Write("Su autor: ");
string? autor = Console.ReadLine();

// Mostrar la ficha del socio
Console.WriteLine();
Console.WriteLine("------ FICHA DE SOCIO ------");
Console.WriteLine($"Nombre: {nombre}");
Console.WriteLine($"Libro favorito: {libro}, de {autor}");
Console.WriteLine($"Fecha de alta: {DateTime.Now:dd/MM/yyyy}");
Console.WriteLine("----------------------------");

