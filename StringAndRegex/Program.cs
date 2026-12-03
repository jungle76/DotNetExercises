using System;

namespace StringAndRegex
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Alege exercitiul pe care vrei sa il rulezi:");
            Console.WriteLine("1 - SumOfArray (Suma elementelor din array)");
            Console.WriteLine("2 - SeparateOddEven (Separare numere pare si impare)");
            Console.WriteLine("3 - MixToStrings (Interclasarea a doua siruri)");
            Console.WriteLine("4 - AlmostOnlyLetters (Verificare propozitie)"); 
            Console.Write("Optiunea ta: ");

            string optiune = Console.ReadLine()!;

            switch (optiune)
            {
                case "1":
                    SumOfArray.Run();
                    break;

                case "2":
                    SeparateOddEven.Run();
                    break;

                case "3":
                    MixToStrings.Run();
                    break;
                case "4":
                    AlmostOnlyLetters.Run();
                    break;

                default:
                    Console.WriteLine("Optiune invalida. Alege 1, 2 sau 3.");
                    break;
            }
        }
    }
}