
using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("es-ES");

// Constante del precio de la multa por día
const decimal precioPorDia = 0.20m;

Console.WriteLine("=== BIBLIOTECA - MULTAS ===");

// Solicitar los datos del socio
Console.Write("Nombre del socio: ");
string nombreSocio = Console.ReadLine() ?? "";

Console.Write("Días de retraso: ");
int diasRetraso = int.Parse(Console.ReadLine() ?? "0");

// Calcular las semanas y los días
int semanas = diasRetraso / 7;
int dias = diasRetraso % 7;

// Calcular la multa
decimal multa = diasRetraso * precioPorDia;

// Mostrar los resultados
Console.WriteLine();
Console.WriteLine("-------- MULTA --------");
Console.WriteLine($"Socio: {nombreSocio}");
Console.WriteLine($"Días de retraso: {diasRetraso}");
Console.WriteLine($"Retraso: {semanas} semanas y {dias} días");
Console.WriteLine($"Precio por día: {precioPorDia:C}");
Console.WriteLine($"Total multa: {multa:C}");
Console.WriteLine("-----------------------");

