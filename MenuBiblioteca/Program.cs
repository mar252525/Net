// Prepara la consola, el catálogo y la variable de la opción:
Console.OutputEncoding = System.Text.Encoding.UTF8;

string[] catalogo = { 
        "El Quijote", 
        "Cien años de soledad", 
        "La sombra del viento", 
        "Platero y yo" 
        };

const decimal MultaPorDia = 0.20m;
const decimal MultaMaxima = 10m;
int opcion;

//Crea el bucle do-while que muestra el menú y lee la opción. Si el usuario no escribe un número, le damos el valor -1, que no corresponde a ninguna opción:

do
{
    Console.WriteLine();
    Console.WriteLine("=== BIBLIOTECA MUNICIPAL ===");
    Console.WriteLine("1. Ver catálogo");
    Console.WriteLine("2. Calcular multa");
    Console.WriteLine("0. Salir");
    Console.Write("Elige una opción: ");

    if (!int.TryParse(Console.ReadLine(), out opcion))
    {
        opcion = -1;
    }

    // Aquí irá el switch
    switch (opcion)
    {
        case 1:
            Console.WriteLine("--- Catálogo ---");
            for (int i = 0; i < catalogo.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {catalogo[i]}");
            }
            break;

        case 2:
            Console.Write("Días de retraso: ");
            if (int.TryParse(Console.ReadLine(), out int dias) && dias >= 0)
            {
                decimal multa = dias * MultaPorDia;
                if (multa > MultaMaxima)
                {
                    multa = MultaMaxima;
                    Console.WriteLine("Se aplica la multa máxima.");
                }
                Console.WriteLine($"Multa: {multa:C}");
            }
            else
            {
                Console.WriteLine("Número de días no válido.");
            }
            break;

        case 0:
            Console.WriteLine("¡Hasta pronto!");
            break;

        default:
            Console.WriteLine("Esa opción no existe.");
            break;
    }

}
while (opcion != 0);

