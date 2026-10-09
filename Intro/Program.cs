namespace Intro
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*  Console.Write("Please input your name: ");
              string name = Console.ReadLine();
              Console.WriteLine("Hello, "+name +"!");*/
            // ex1
            /* //int a;
             int b;
             int sum=0;
             Console.Write("Please input the first number: ");
             a = int.Parse(Console.ReadLine());
             Console.Write("Please input the second number: ");
             b = int.Parse(Console.ReadLine());
             sum = a + b;
             Console.WriteLine("The sum of " + a + " and " + b + " is: " + sum);
            Console.WriteLine("a+b=" +sum);
            Console.WriteLine("{0}+{1}={2}",a,b,sum);
            Console.WriteLine($"{a}+{b}={sum}");*/
            // ex2
            int number;
            List<int> numbers = new List<int>();
            do
            {
                Console.WriteLine("Insert a number: ");
                int.TryParse(Console.ReadLine(), out number);
                numbers.Add(number);
            } while (number % 100 != 0);
            Console.WriteLine();
            foreach (int n in numbers)            
                Console.WriteLine(n);

            }

    }
}
