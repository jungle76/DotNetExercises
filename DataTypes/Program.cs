namespace DataTypes;

class Program
{
    static void Main()
    {
        ////ex 1
        ////    string input;
        ////    int noA = 0;
        ////    int noD = 0;
        ////    int noS = 0;
        ////    input = Console.ReadLine();
        ////    foreach (char c in input)

        ////    {

        ////        if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z'))            
        ////            noA++;          

        ////        else if (c >= '0' && c <= '9')            
        ////            noD++;          

        ////        else            
        ////            noS++;

        ////    }
        ////    Console.WriteLine("Number of Alpabets in the string is : " + noA);
        ////    Console.WriteLine("Number of Digits in the string is : " + noD);
        ////    Console.WriteLine("Number of Special characters in the string is : " + noS);
        ////}

        ////ex 2
        ////    Console.Write("Input distance(m): ");
        ////        float m = float.Parse(Console.ReadLine());

        ////        Console.Write("Input time(h): ");
        ////        float h = float.Parse(Console.ReadLine());

        ////        Console.Write("Input time(min): ");
        ////        float min = float.Parse(Console.ReadLine());

        ////        Console.Write("Input time(s): ");
        ////        float s = float.Parse(Console.ReadLine());

        ////    // Calculam timpul total in secunde si ore;
        ////        float totalSec = (h * 3600) + (min * 60) + s;
        ////        float totalOre = totalSec / 3600;

        ////    // Calculam viteza in m/s si km/h
        ////        float vitezaMs = m / totalSec;
        ////        float vitezaKmh = (m / 1000) / totalOre;
        ////        float vitezaMph = vitezaKmh / 1.609344f;



        ////    Console.WriteLine("Your speed in m/s is " + vitezaMs);
        ////        Console.WriteLine("Your speed in km/h is " + vitezaKmh);
        ////    Console.WriteLine("Your speed in miles/h is " + vitezaMph);

        //Console.Write("Number to convert: ");
        //int n = int.Parse(Console.ReadLine());    

        //string result = "";
        //while (n > 0)
        //{
        //    int rest = n % 2;       
        //    result = rest + result;    
        //    n = n / 2;

        //}            
        //  Console.WriteLine(result);
        //ex 4
        Console.Write("coordinata x: ");
        int x = int.Parse(Console.ReadLine());
        Console.Write("coordinata y: ");
        int y = int.Parse(Console.ReadLine());
        if (x > 0 && y > 0)
        {
            Console.WriteLine("Coordonatele se afla in cadranul 1");
        }
        else if (x < 0 && y > 0)
        {
            Console.WriteLine("Coordonatele se afla in cadranul 2");
        } 
            else if (x < 0 && y < 0)
            {
                Console.WriteLine("Coordonatele se afla in cadranul 3");
            }
            else if (x > 0 && y < 0)
            {
                Console.WriteLine("Coordonatele se afla in cadranul 4");
            }
            else

            {
                Console.WriteLine("Coordonatele se afla pe axa");


            }
        }

    }






