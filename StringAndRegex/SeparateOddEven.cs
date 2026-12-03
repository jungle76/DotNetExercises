using System;

namespace StringAndRegex;


class SeparateOddEven
{
    public static void Run()
    {
        Console.Write("Input the number of elements to be stored in the array :");
        int n = int.Parse(Console.ReadLine()!);

        int[] numere = new int[n];
        int[] pare = new int[n];
        int[] impare = new int[n];

        int countPare = 0, countImpare = 0;

        Console.WriteLine($"Input {n} elements in the array :");

        for (int i = 0; i < n; i++)
        {
            Console.Write($"element - {i} : ");
            numere[i] = int.Parse(Console.ReadLine()!);

            if (numere[i] % 2 == 0)
                pare[countPare++] = numere[i];
            else
                impare[countImpare++] = numere[i];
        }

        Console.WriteLine("The Even elements are:");
        for (int i = 0; i < countPare; i++)
            Console.Write(pare[i] + " ");

        Console.WriteLine("\nThe Odd elements are :");
        for (int i = 0; i < countImpare; i++)
            Console.Write(impare[i] + " ");
    }
}