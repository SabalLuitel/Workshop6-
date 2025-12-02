using System;
using System.Collections.Generic;
using System.Linq;

namespace LinqTask6Demo
{
    class Program
    {
        static void Main(string[] args)
        {
            // Sample data
            var bookings = new List<TravelBooking>
            {
                new TravelBooking { CustomerName = "Sita",  Destination = "Kathmandu", Price = 8000,  IsInternational = false },
                new TravelBooking { CustomerName = "Ram",   Destination = "Delhi",      Price = 12000, IsInternational = true  },
                new TravelBooking { CustomerName = "Bina",  Destination = "Pokhara",    Price = 6000,  IsInternational = false },
                new TravelBooking { CustomerName = "Kamal", Destination = "Dubai",      Price = 45000, IsInternational = true  },
                new TravelBooking { CustomerName = "Rita",  Destination = "Biratnagar", Price = 7000,  IsInternational = false }
            };

            // -------------------------------------------------------
            // (Assume we already filtered the list – for example,
            // here we keep only bookings with price >= 7000)
            // -------------------------------------------------------
            var filtered = bookings.Where(b => b.Price >= 7000);

            // 1. Transform (project) into a new list with:
            //    CustomerName, Destination, Category ("International"/"Domestic"), Price
            var projected = filtered
                .Select(b => new
                {
                    b.CustomerName,
                    b.Destination,
                    Category = b.IsInternational ? "International" : "Domestic",
                    b.Price
                });

            // 2. Sort by Category (Domestic first, then International),
            //    then by Price (ascending)
            var sorted = projected
                .OrderBy(x => x.Category == "Domestic" ? 0 : 1) // Domestic = 0, International = 1
                .ThenBy(x => x.Price);

            // 3. Display in a clean format
            Console.WriteLine("Customer\tDestination\tCategory\t\tPrice");
            Console.WriteLine("-------------------------------------------------------------");

            foreach (var item in sorted)
            {
                Console.WriteLine(
                    $"{item.CustomerName,-8}\t{item.Destination,-11}\t{item.Category,-13}\tRs. {item.Price}");
            }

            Console.ReadLine();
        }
    }
}
