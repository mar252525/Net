Console.OutputEncoding = System.Text.Encoding.UTF8;

string[] catalogo = { "El Quijote", "Cien años de soledad", "La sombra del viento", "Platero y yo" };
int opcion;

do
{
    MostrarMenu();
    opcion = LeerNumero("Elige una opción: ");

    switch (opcion)
    {
        case 1:
            MostrarCatalogo(catalogo);
            break;
        case 2:
            int diasRetraso = LeerNumero("Días de retraso: ");
            Console.WriteLine($"Multa: {CalcularMulta(diasRetraso):C}");
            break;
        case 3:
            CalcularRitmoLectura();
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

//Debajo, añade los métodos, uno a uno. Primero el que muestra el menú:
//METODO
void MostrarMenu()
{
    Console.WriteLine();
    Console.WriteLine("=== BIBLIOTECA MUNICIPAL ===");
    Console.WriteLine("1. Ver catálogo");
    Console.WriteLine("2. Calcular multa");
    Console.WriteLine("3. Ritmo de lectura");
    Console.WriteLine("0. Salir");
}

//  Un método para leer números. Insiste hasta que el usuario escriba un número válido. 
// Lo usan todas las opciones, y así no se repite código:

int LeerNumero(string mensaje)
{
    int numero;
    Console.Write(mensaje);
    while (!int.TryParse(Console.ReadLine(), out numero))
    {
        Console.Write("Eso no es un número. Inténtalo otra vez: ");
    }
    return numero;
}

// El catálogo y la multa. Cada método recibe lo que necesita por parámetro:
void MostrarCatalogo(string[] libros)
{
    Console.WriteLine("--- Catálogo ---");
    for (int i = 0; i < libros.Length; i++)
    {
        Console.WriteLine($"{i + 1}. {libros[i]}");
    }
}

decimal CalcularMulta(int dias)
{
    const decimal MultaPorDia = 0.20m;
    const decimal MultaMaxima = 10m;

    if (dias <= 0)
    {
        return 0;
    }

    decimal multa = dias * MultaPorDia;
    if (multa > MultaMaxima)
    {
        multa = MultaMaxima;
    }
    return multa;
}

//La opción nueva, con try/catch:
void CalcularRitmoLectura()
{
    int paginas = LeerNumero("Páginas del libro: ");
    int dias = LeerNumero("Días que tardaste en leerlo: ");

    try
    {
        int ritmo = paginas / dias;
        Console.WriteLine($"Leíste unas {ritmo} páginas al día.");
    }
    catch (DivideByZeroException)
    {
        Console.WriteLine("Los días no pueden ser 0.");
    }
}


