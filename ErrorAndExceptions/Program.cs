using System;

namespace ErrorAndExceptions
{
    class Program
    {
        static void Main(string[] args)
        {
            Temperature t = new Temperature();
            t.temp = 0;

            try
            {
                t.DisplayTemp();
            }
            catch (TempisZeroException e)
            {
                Console.WriteLine("TempisZeroException: {0}", e.Message);
            }
        }
    }
}