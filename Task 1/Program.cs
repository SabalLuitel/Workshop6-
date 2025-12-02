using System;

namespace ExpressionBodiedDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create a rectangle object and set values
            Rectangle rect = new Rectangle
            {
                Length = 5.0,
                Breadth = 3.0
            };

            // Display details
            Console.WriteLine(rect.ShowDetails());

            // Display area
            Console.WriteLine($"Area: {rect.GetArea()}");

            // Display perimeter
            Console.WriteLine($"Perimeter: {rect.GetPerimeter()}");

            Console.ReadLine(); // Keep console window open
        }
    }
}
