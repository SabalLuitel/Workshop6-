using System;

namespace CustomDelegateDemo
{
    // Delegate that accepts two integers and returns an integer
    public delegate int Calculate(int x, int y);

    public static class MathOperations
    {
        public static int Add(int a, int b)
        {
            return a + b;
        }

        public static int Subtract(int a, int b)
        {
            return a - b;
        }
    }
}
