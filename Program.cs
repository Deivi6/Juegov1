using System;

class JuegoAdivinaNumero
{
    static void Main()
    {
        // 1. Solicitar al usuario el número máximo
        Console.Write("Ingresa el número máximo para adivinar: ");
        int maxNum;
        
        // Intentamos convertir a entero
        if (!int.TryParse(Console.ReadLine(), out maxNum))
        {
            Console.WriteLine("Entrada inválida. Debe ser un número entero.");
            return;
        }

        // 2. Verificar que el número máximo sea mayor que cero
        if (maxNum <= 0)
        {
            Console.WriteLine("El número máximo debe ser mayor que cero. No se puede jugar.");
            return;
        }

        // 3. Generar un número aleatorio entre 0 y el número máximo
        Random rnd = new Random();
        int numeroSecreto = rnd.Next(0, maxNum + 1); // +1 porque Next es exclusivo del límite superior

        // 4. Pedir al usuario el número que intenta adivinar
        Console.Write($"Adivina el número entre 0 y {maxNum}: ");
        int intento;
        if (!int.TryParse(Console.ReadLine(), out intento))
        {
            Console.WriteLine("Entrada inválida. Debe ser un número entero.");
            return;
        }

        // 5. Verificar si el usuario ganó o perdió
        if (intento == numeroSecreto)
        {
            Console.WriteLine("¡Felicidades! ¡Adivinaste el número!");
        }
        else
        {
            Console.WriteLine($"Lo siento, perdiste. El número correcto era {numeroSecreto}.");
        }
    }
}

