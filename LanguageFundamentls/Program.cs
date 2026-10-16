namespace LanguageFundamentls
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //Console.WriteLine("Dati a=");
            //int a = int.Parse(Console.ReadLine());
            //Console.WriteLine("Dati b=");
            //int b = int.Parse(Console.ReadLine());



            //Console.WriteLine("Valoare lui a inainte de schimbare: " + a);
            //Console.WriteLine("Valoare lui b inainte de schimbare: " + b);
            //var result = Swap(a, b);
            //Console.WriteLine("Valoare lui a dupa schimbare: " + result.Item1);
            //Console.WriteLine("Valoare lui b dupa schimbare: " + result.Item2);
            Console.WriteLine("Dati a=");
            int a = int.Parse(Console.ReadLine());
            if (a == 0)
            {
                Console.WriteLine("a nu poate fi 0");
                Console.WriteLine("Dati a=");
                 a = int.Parse(Console.ReadLine());


            }
            Console.WriteLine("Dati b=");           
            int b = int.Parse(Console.ReadLine());
            int x = -b / a;
            Console.WriteLine("Rezultatul ecuatiei este x=" + x);
            Console.WriteLine("Solutia ecuatiei este {0}*x+{1}={2}", a, b, x);

        }

        public static (int, int) Swap(int a, int b)
        {
            int aux;
            aux = a;
            a = b;
            b = aux;
            return (a, b);
        }
    }
}

