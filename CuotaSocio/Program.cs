
Console.OutputEncoding = System.Text.Encoding.UTF8;

// PROGRAMA PRINCIPAL

decimal total = 0m;

Console.WriteLine("=== BIBLIOTECA MUNICIPAL ===");
Console.WriteLine("=== CUOTA DEL CARNÉ DE SOCIO ===");

int cantidad = LeerNumero("¿Cuántos socios desea registrar? ");

for (int i = 0; i < cantidad; i++)
{
    Console.WriteLine($"\nSocio número {i + 1}");

    int edad = LeerNumero("Introduce la edad: ");

    try
    {
        decimal cuota = CalcularCuota(edad);

        Console.WriteLine($"Cuota anual: {cuota} €");

        total = total + cuota;
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

Console.WriteLine($"\nTotal a cobrar: {total} €");


// MÉTODO 1: Leer un número

static int LeerNumero(string mensaje)
{
    int numero;

    do
    {
        Console.Write(mensaje);

        if (int.TryParse(Console.ReadLine(), out numero))
        {
            return numero;
        }

        Console.WriteLine("Introduce un número válido.");

    } while (true);
}


// MÉTODO 2: Calcular la cuota

static decimal CalcularCuota(int edad)
{
    if (edad < 0 || edad > 120)
    {
        throw new ArgumentException(
            "La edad debe estar entre 0 y 120 años.");
    }
    else if (edad < 12)
    {
        return 0m;
    }
    else if (edad < 18)
    {
        return 5m;
    }
    else if (edad < 65)
    {
        return 15m;
    }
    else
    {
        return 0m;
    }
}

