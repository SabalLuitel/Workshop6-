using System;
using System.Collections.Generic;
using System.Linq;

namespace LinqBasicsDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            // ---------- 1. Selecting / Projection ----------
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

            // square each number and store in a new collection
            var squaredNumbers = numbers.Select(n => n * n);

            Console.WriteLine("Squared numbers:");
            foreach (var n in squaredNumbers)
            {
                Console.WriteLine(n);
            }

            Console.WriteLine();

            // ---------- 2. Filtering (Where) ----------
            List<Book> books = new List<Book>
            {
                new Book { Title = "C# Basics",      Price = 800 },
                new Book { Title = "Advanced C#",    Price = 1500 },
                new Book { Title = "LINQ in Action", Price = 1200 },
                new Book { Title = "Intro to DBMS",  Price = 950 }
            };

            // books priced above Rs. 1000
            var premiumBooks = books.Where(b => b.Price > 1000);

            Console.WriteLine("Premium books (Price > 1000):");
            foreach (var book in premiumBooks)
            {
                Console.WriteLine($"{book.Title} - Rs. {book.Price}");
            }

            Console.WriteLine();

            // ---------- 3. Sorting (OrderBy) ----------
            List<Student> students = new List<Student>
            {
                new Student { Name = "Sita" },
                new Student { Name = "Ram" },
                new Student { Name = "Anil" },
                new Student { Name = "Bina" },
                new Student { Name = "Kamal" }
            };

            // sort names alphabetically
            var sortedStudents = students.OrderBy(s => s.Name);

            Console.WriteLine("Students sorted alphabetically:");
            foreach (var s in sortedStudents)
            {
                Console.WriteLine(s.Name);
            }

            Console.ReadLine();
        }
    }
}
