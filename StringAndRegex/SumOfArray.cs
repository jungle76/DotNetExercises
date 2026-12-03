namespace StringAndRegex;

using System;

class SumOfArray    
{
    public static void Run()
    {
     
        Console.Write("Nr elemente :");
        int n = int.Parse(Console.ReadLine()!);

        int[] numere = new int[n];
        int suma = 0;

        Console.WriteLine($"Input {n} elements in the array :");

        for (int i = 0; i < n; i++)
        {
            Console.Write($"element - {i} : ");
            numere[i] = int.Parse(Console.ReadLine()!);
            suma += numere[i];
        }

        Console.WriteLine($"Suma elementelor : {suma}");
    }
}