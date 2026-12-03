using System;

namespace StringAndRegex
{
    class MixToStrings
    {
        public static string MixTwoStrings(string s1, string s2)
        {
            string rezultat = "";
            int lungimeMaxima = Math.Max(s1.Length, s2.Length);

            for (int i = 0; i < lungimeMaxima; i++)
            {
                if (i < s1.Length)
                {
                    rezultat += s1[i];
                }

                if (i < s2.Length)
                {
                    rezultat += s2[i];
                }
            }

            return rezultat;
        }

        public static void Run()
        {
            
            Console.WriteLine(MixTwoStrings("aaa", "BBB"));      
            Console.WriteLine(MixTwoStrings("good one", "111"));  

           
            Console.Write("\nIntrodu primul text: ");
            string primul = Console.ReadLine()!;

            Console.Write("Introdu al doilea text: ");
            string alDoilea = Console.ReadLine()!;

            Console.WriteLine("Rezultat: " + MixTwoStrings(primul, alDoilea));
        }
    }
}