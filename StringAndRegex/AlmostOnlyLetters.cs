using System;
using System.Text.RegularExpressions;

namespace StringAndRegex
{
    class AlmostOnlyLetters
    {
        public static bool CheckAlmostOnlyLetters(string text)
        {

            string pattern = @"^[a-zA-Z]+( [a-zA-Z]+)*\.$";

            return Regex.IsMatch(text, pattern);
        }

        public static void Run()
        {
            
            Console.WriteLine(CheckAlmostOnlyLetters("She is nice.")); 
            Console.WriteLine(CheckAlmostOnlyLetters("true 222."));   

            Console.Write("\nIntrodu o propozitie de verificat: ");
            string input = Console.ReadLine()!;

            Console.WriteLine("Rezultat: " + CheckAlmostOnlyLetters(input));
        }
    }
}