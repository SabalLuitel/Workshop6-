using System;

namespace CustomDelegateDemo
{
    // Delegate that takes a price and returns the discounted price
    public delegate double DiscountStrategy(double price);

    public static class DiscountOperations
    {
        // 20% off
        public static double FestivalDiscount(double price)
        {
            return price - (price * 0.20);
        }

        // 10% off
        public static double SeasonalDiscount(double price)
        {
            return price - (price * 0.10);
        }

        // No discount
        public static double NoDiscount(double price)
        {
            return price;
        }

        // Task 2.1 – uses a delegate to calculate final price
        public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
        {
            return strategy(originalPrice);
        }
    }
}
