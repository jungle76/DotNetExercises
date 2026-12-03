﻿namespace ControlFlow
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Dati un numar real:");
            double numar1 = double.Parse(Console.ReadLine() ?? "0");
            Console.Write("Dati al doilea numar real:");
            double numar2 = double.Parse(Console.ReadLine() ?? "0");

            Console.Write("Alegeti o operatie(+, -, *, /) : ");
            char.TryParse(Console.ReadLine(), out char parsedChar);

            Calculator calculator = new Calculator();
            double rezultat = calculator.Calculate(numar1, numar2, parsedChar);
            Console.WriteLine("Rezultatul este: " + rezultat);
        }
    }
}