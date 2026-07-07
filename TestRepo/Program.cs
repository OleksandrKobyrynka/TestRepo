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

            Console.WriteLine("Testing:");

            Console.WriteLine(Calculator.Add(-32131, -122));
            Console.WriteLine(Calculator.Subtract(-32131, -122));
            Console.WriteLine(Calculator.Multiply(-32131, -122));
            Console.WriteLine(Calculator.Divide(-32131, 0));
        }
    }
}
