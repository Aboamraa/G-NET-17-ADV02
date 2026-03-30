using C__Advanced___Online_Store_Order_Processing.Helpers;
using C__Advanced___Online_Store_Order_Processing.Models;

namespace Online_Store_Order_Processing
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> catalog = new()
            {

                new Product { Id = 1, Name = "Laptop", Category="Electronics",Price= 1200, Stock= 10 },
                new Product { Id=2,Name="Phone", Category="Electronics", Price=800, Stock=25 },
                new Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
                new Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
                new Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
                new Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
                new Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
                new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },

            };

            Console.WriteLine("--- Electronics —--");
            Product.SearchProducts(catalog, p => p.Category.Equals("Electronics")).ForEach((p) => Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})"));

            Console.WriteLine("\n--- Under $50 --- ");
            Product.SearchProducts(catalog, p => p.Price < 50).ForEach((p) => Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})")); ; // here we use Func because we need a boolean return value to filter the products or we can use Predicate as well because it is a specialized version of Func that returns a boolean value



            // Report and Action delegate
            Action<Product> shortReport = p => Console.WriteLine($"{p.Name} - ${p.Price}");
            Action<Product> detailedReport = p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock} ");

            Console.WriteLine("\n--- Short Report ---");
            Product.PrintReport(catalog, shortReport); // here we use Action because we just want to perform an action (printing) without returning any value


            Console.WriteLine("\n--- Detailed Report ---");
            Product.PrintReport(catalog, detailedReport);


            // Transform Products

            Console.WriteLine("\n--- Summary List ---");
            Product.TransformProducts(catalog, p => $"{p.Name} (${p.Price})").ForEach(Console.WriteLine); // here we use Func because we need  a string return value


            Console.WriteLine("\n--- Price Labels ---");
            Product.TransformProducts(catalog, p => $"{p.Name}: " + (p.Price > 100 ? "Expensive!" : "Affordable")).ForEach(Console.WriteLine); // here we use Func because we need  a string return value



            // Filter Products

            Console.WriteLine("\n--- Low-Stock Alert --- ");
            Product.FilterProducts(catalog, p => p.Stock < 20).ForEach(p => Console.WriteLine($"[LOW STOCK] {p.Name} Only {p.Stock} left!")); // Here we use Predicate because we need a boolean return value to filter the products
        }
    }
}
