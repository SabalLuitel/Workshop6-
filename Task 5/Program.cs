using System;
using System.Collections.Generic;
using System.Linq;

namespace LinqContinuedDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            // ================= 1. Aggregation Operators =================
            List<CashierSale> cashierSales = new List<CashierSale>
            {
                new CashierSale { CashierName = "Sita",  SalesAmount = 5000 },
                new CashierSale { CashierName = "Ram",   SalesAmount = 7200 },
                new CashierSale { CashierName = "Bina",  SalesAmount = 4300 },
                new CashierSale { CashierName = "Kamal", SalesAmount = 9800 }
            };

            int totalCashiers = cashierSales.Count();
            double totalSales = cashierSales.Sum(c => c.SalesAmount);
            double highestSale = cashierSales.Max(c => c.SalesAmount);
            double lowestSale = cashierSales.Min(c => c.SalesAmount);
            double avgSale = cashierSales.Average(c => c.SalesAmount);

            Console.WriteLine("=== Supermarket Sales Summary ===");
            Console.WriteLine($"Total cashiers: {totalCashiers}");
            Console.WriteLine($"Total sales   : {totalSales}");
            Console.WriteLine($"Highest sale  : {highestSale}");
            Console.WriteLine($"Lowest sale   : {lowestSale}");
            Console.WriteLine($"Average sale  : {avgSale}");
            Console.WriteLine();

            // ================= 2. Quantifier Operators (Any / All) =================
            List<Applicant> applicants = new List<Applicant>
            {
                new Applicant { Name = "Amit",  Age = 19 },
                new Applicant { Name = "Nima",  Age = 22 },
                new Applicant { Name = "Sanjay",Age = 17 },
                new Applicant { Name = "Rita",  Age = 20 }
            };

            bool anyUnder18 = applicants.Any(a => a.Age < 18);
            bool allAbove16 = applicants.All(a => a.Age > 16);

            Console.WriteLine("=== Election Applicants Check ===");
            Console.WriteLine($"Any applicant under 18?  {anyUnder18}");
            Console.WriteLine($"Every applicant above 16? {allAbove16}");
            Console.WriteLine();

            // ================= 3. Element Operators =================
            List<Music> songs = new List<Music>
            {
                new Music { Title = "Song A", DurationSeconds = 180 }, // 3 min
                new Music { Title = "Song B", DurationSeconds = 240 }, // 4 min
                new Music { Title = "Song C", DurationSeconds = 260 }, // 4:20
                new Music { Title = "Song D", DurationSeconds = 600 }  // 10 min
            };

            var firstSong = songs.First();
            var lastSong = songs.Last();

            var firstAbove4Min = songs.First(s => s.DurationSeconds > 240); // > 4 min

            // Safe result for first song longer than 10 minutes
            var longerThan10 = songs.FirstOrDefault(s => s.DurationSeconds > 600);

            Console.WriteLine("=== Music App Info ===");
            Console.WriteLine($"First song : {firstSong.Title}");
            Console.WriteLine($"Last song  : {lastSong.Title}");
            Console.WriteLine($"First song > 4 min: {firstAbove4Min.Title}");

            if (longerThan10 != null)
            {
                Console.WriteLine($"First song > 10 min: {longerThan10.Title}");
            }
            else
            {
                Console.WriteLine("No song longer than 10 minutes found.");
            }

            Console.ReadLine();
        }
    }
}
