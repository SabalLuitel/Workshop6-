using System;

namespace BuiltInDelegateDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] values = { 2, 5, 8, 11, 14, 20, 3, 9 };

            Console.WriteLine("Even numbers:");
            NumberProcessor.ProcessNumbers(values, n => n % 2 == 0);

            Console.WriteLine("\nNumbers greater than 10:");
            NumberProcessor.ProcessNumbers(values, n => n > 10);

            Console.ReadLine();
        }
    }
}
