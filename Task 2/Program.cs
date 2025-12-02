using System;

namespace CustomDelegateDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            // -------- Part 1: Calculate delegate (Add & Subtract) --------
            Calculate calc;   // variable of delegate type

            calc = MathOperations.Add;
            int sum = calc(10, 5);
            Console.WriteLine($"Add(10, 5) = {sum}");

            calc = MathOperations.Subtract;
            int diff = calc(10, 5);
            Console.WriteLine($"Subtract(10, 5) = {diff}");

            Console.WriteLine();

            // -------- Part 2: DiscountStrategy & CalculateFinalPrice --------
            double originalPrice = 1000.0;
            Console.WriteLine($"Original price: {originalPrice}");

            // Call CalculateFinalPrice with each discount method
            Console.WriteLine("Festival Discount (20% off): " +
                DiscountOperations.CalculateFinalPrice(originalPrice, DiscountOperations.FestivalDiscount));

            Console.WriteLine("Seasonal Discount (10% off): " +
                DiscountOperations.CalculateFinalPrice(originalPrice, DiscountOperations.SeasonalDiscount));

            Console.WriteLine("No Discount: " +
                DiscountOperations.CalculateFinalPrice(originalPrice, DiscountOperations.NoDiscount));

            Console.WriteLine();

            // Task 2.3 – 30% discount using lambda expression
            Console.WriteLine("30% Discount with Lambda: " +
                DiscountOperations.CalculateFinalPrice(originalPrice, p => p - (p * 0.30)));

            Console.ReadLine(); // keep console window open
        }
    }
}
