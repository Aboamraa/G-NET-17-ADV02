using C__Advanced___Online_Store_Order_Processing.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Advanced___Online_Store_Order_Processing.Models
{
    public class Product
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; } // "Electronics", "Clothing", "Food", "Books" 
        public double Price { get; set; }
        public int Stock { get; set; }
        public Product() { }
        public Product(int id, string name, string category, double price, int stock)
        {
            Id = id;
            Name = name;
            Category = category;
            Price = price;
            Stock = stock;
        }

        public static List<Product> SearchProducts(List<Product> items, Func<Product, bool> filterCondition)
        {
            List<Product> result = new();

            foreach (var item in items)
                if (filterCondition.Invoke(item))
                    result.Add(item);
            return result;
        }


        public static void PrintReport(List<Product> products, Action<Product> action)
        {
            foreach (var product in products)
                action.Invoke(product);
        }

        public static List<string> TransformProducts(List<Product> products, Func<Product, string> transformation)
        {
            List<string> result = new();
            foreach (var product in products)
                result.Add(transformation.Invoke(product));
            return result;
        }

        public static List<Product> FilterProducts(List<Product> products, Predicate<Product> filterCondition)
        {
            List<Product> result = new();
            foreach (var product in products)
                if (filterCondition.Invoke(product))
                    result.Add(product);
            return result;
        }
        override public string ToString()
        {
            return $"#{Id} Product: {Name}, Category: {Category}, Price: ${Price}, Stock: {Stock}";
        }
    }

}
