
// Console.OutputEncoding = System.Text.Encoding.UTF8;

// // Declaramos las constantes del juego
// const int AnioCorrecto = 1605;
// const int MaxIntentos = 5;

// // Variables para controlar el juego
// int intentos = 0;
// bool acertado = false;

// Console.WriteLine("=== ADIVINA EL AÑO ===");
// Console.WriteLine("¿En qué año se publicó El Quijote?");
// Console.WriteLine("Tienes 5 intentos.");

// // Repetimos mientras queden intentos
// while (intentos < MaxIntentos)
// {
//     Console.Write("Introduce un año: ");

//     // Validamos que el usuario escriba un número
//     if (!int.TryParse(Console.ReadLine(), out int anio))
//     {
//         Console.WriteLine("Introduce un número válido.");
//         continue;
//     }

//     // Aumentamos el contador de intentos
//     intentos++;

//     if (anio == AnioCorrecto)
//     {
//         acertado = true;
//         Console.WriteLine($"¡Correcto! Lo has adivinado en {intentos} intentos.");
//         break;
//     }
//     else if (anio < AnioCorrecto)
//     {
//         Console.WriteLine("Es más tarde");
//     }
//     else
//     {
//         Console.WriteLine("Es antes");
//     }

//     Console.WriteLine($"Intentos restantes: {MaxIntentos - intentos}");
// }

// // Mostramos la respuesta si no ha acertado
// if (!acertado)
// {
//     Console.WriteLine("Se han acabado los intentos.");
//     Console.WriteLine($"La respuesta correcta es {AnioCorrecto}.");
// }

/// <summary>
/// Otra Forma
/// </summary>
// Console.OutputEncoding = System.Text.Encoding.UTF8;

// // Constantes del juego
// const int AnioCorrecto = 1605;
// const int MaxIntentos = 5;

// // Variables del juego
// int intentos = 0;
// int anio;
// bool acertado = false;

// Console.WriteLine("=== ADIVINA EL AÑO ===");
// Console.WriteLine("¿En qué año se publicó El Quijote?");
// Console.WriteLine("Tienes 5 intentos.");

// do
// {
//     Console.Write("Introduce un año: ");

//     // Validamos que sea un número entero
//     if (!int.TryParse(Console.ReadLine(), out anio))
//     {
//         Console.WriteLine("Introduce un número válido.");
//         continue;
//     }

//     // Contamos solamente los intentos válidos
//     intentos++;

//     switch (anio)
//     {
//         case AnioCorrecto:
//             acertado = true;
//             Console.WriteLine($"¡Correcto! Lo has adivinado en {intentos} intentos.");
//             break;

//         case < AnioCorrecto:
//             Console.WriteLine("Es más tarde");
//             break;

//         case > AnioCorrecto:
//             Console.WriteLine("Es antes");
//             break;
//     }

//     if (!acertado)
//     {
//         Console.WriteLine($"Intentos restantes: {MaxIntentos - intentos}");
//     }

// }
// while (intentos < MaxIntentos && !acertado);

// // Mostrar la respuesta si pierde
// if (!acertado)
// {
//     Console.WriteLine("Se han acabado los intentos.");
//     Console.WriteLine($"La respuesta correcta es {AnioCorrecto}.");
// }

//otra Forma

Console.OutputEncoding = System.Text.Encoding.UTF8;
const int AnioCorrecto = 1605;
const int MaxIntentos = 5;
int intentos = 0;
bool acertado = false;

Console.WriteLine("=== ADIVINA EL AÑO ===");
Console.WriteLine("¿En qué año se publicó la primera parte de El Quijote?");

while (intentos < MaxIntentos)
{
    Console.Write($"Intento {intentos + 1} de {MaxIntentos}: ");
    if (!int.TryParse(Console.ReadLine(), out int anio))
    {
        Console.WriteLine("Debes introducir un número.");
        continue;
    }
    intentos++;
    if (anio == AnioCorrecto)
    {
        Console.WriteLine($"¡Correcto! Lo has adivinado en {intentos} intentos.");
        acertado = true;
        break;
    }
    else if (anio < AnioCorrecto)
    {
        Console.WriteLine("Es más tarde.");
    }
    else
    {
        Console.WriteLine("Es antes.");
    }
}
if (!acertado)
{
    Console.WriteLine("Has agotado los intentos.");
    Console.WriteLine($"El año correcto era {AnioCorrecto}.");
}
