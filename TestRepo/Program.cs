namespace TestRepo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PrintClass.PrintHelloWorld();
            PrintClass.PrintGoodbye();

            Console.WriteLine("=============");

            Console.WriteLine(Calculator.Add(5, 10));
            Console.WriteLine(Calculator.Subtract(10, 5));
            Console.WriteLine(Calculator.Multiply(5, 10));
            Console.WriteLine(Calculator.Divide(10, 5));

            Console.WriteLine("More calculations:");

            Console.WriteLine(Calculator.Add(20, 30));
            Console.WriteLine(Calculator.Subtract(30, 20));
            Console.WriteLine(Calculator.Multiply(20, 30));
            Console.WriteLine(Calculator.Divide(30, 20));
        }
    }
}
