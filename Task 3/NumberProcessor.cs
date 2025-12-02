using System;

namespace BuiltInDelegateDemo
{
    public static class NumberProcessor
    {
        // Method that takes an array and a Func<int, bool> as the condition
        public static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
        {
            foreach (int n in numbers)
            {
                if (condition(n))
                {
                    Console.WriteLine(n);
                }
            }
        }
    }
}
