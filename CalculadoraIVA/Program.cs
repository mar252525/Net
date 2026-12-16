
using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("es-ES");

// Constante del IVA
const decimal IVA = 0.21m;

Console.WriteLine("=== TIENDA DE LA BIBLIOTECA ===");

// Solicitar los datos
Console.Write("Producto: ");
string producto = Console.ReadLine() ?? "";

Console.Write("Precio sin IVA: ");
decimal precio = decimal.Parse(Console.ReadLine() ?? "0");

Console.Write("Unidades: ");
int unidades = int.Parse(Console.ReadLine() ?? "0");

// Realizar los cálculos
decimal subtotal = precio * unidades;
decimal importeIva = subtotal * IVA;
decimal total = subtotal + importeIva;

// Mostrar el tique
Console.WriteLine();
Console.WriteLine("---------- TIQUE ----------");
Console.WriteLine($"{unidades} x {producto} a {precio:C}");
Console.WriteLine($"Subtotal:   {subtotal:C}");
Console.WriteLine($"IVA (21 %): {importeIva:C}");
Console.WriteLine($"TOTAL:      {total:C}");
Console.WriteLine("---------------------------");

