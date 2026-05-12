using System;

class Program
{
    static void Main()
    {
        // Dos arreglos paralelos: productos[i] y precios[i] son el mismo artículo
        string[] productos = { "Leche", "Pan", "Huevo", "Arroz", "Frijol" };
        double[] precios   = { 22.50,   18.00,  45.00,   32.50,   28.00  };
        
        Console.WriteLine("=== Lista de compras ===\n");

        // Recorremos y mostramos cada producto, acumulando el total
        double total = 0;
        for (int i = 0; i < productos.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {productos[i],-8} ${precios[i]:F2}");
            total += precios[i]; // sumamos el precio de este producto al total
        }

        //Console.WriteLine($"\nTotal a pagar: ${total:F2}");
        
    }
}

