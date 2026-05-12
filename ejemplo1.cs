using System;

class Program
{
    static void Main()
    {
        // Declaramos un arreglo de 5 calificaciones
        int[] notas = { 85, 92, 78, 95, 61 };

        // Recorremos e imprimimos cada una con su posición
        for (int i = 0; i < notas.Length; i++)
        {
            Console.WriteLine($"Posicion [{i}]: {notas[i]}");
        }

        // Mostramos cuántos elementos tiene
        Console.WriteLine($"\nTotal de elementos: {notas.Length}");

        // Accedemos a uno específico
        Console.WriteLine($"Primera nota: {notas[0]}");
        Console.WriteLine($"Ultima nota:  {notas[notas.Length - 1]}");
    }
}
