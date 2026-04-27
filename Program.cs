using Linq_1.DataSources;
using Linq_1.Models;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Numerics;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace Linq_1_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1 . Get all products from the "Seafood" category. Print each product's name and price
            var products = Source.ProductList
                .Where(p => p.Category == "Seafood")
                .Select(p => new { p.ProductName,Price= p.UnitPrice });
            foreach (var product in products)
            {
                Console.WriteLine(product);
            }
            // 2. Get a list of only the product names from ProductList. Print each name.
            var productNames = Source.ProductList
                .Select(p => p.ProductName);
            foreach (var name in productNames)
            {
                Console.WriteLine(name);
            }
            // 3. Sort all products by UnitPrice (ascending). Print each  product's name and price.
            var sortedProducts = Source.ProductList
                .OrderBy(p => p.UnitPrice)
                .Select(p => new { p.ProductName,Price= p.UnitPrice });
            foreach (var product in sortedProducts)
            {
                Console.WriteLine(product);
            }
            //4. Get all products where UnitPrice is between 10 and 30
            var productsInRnge = Source.ProductList
                .Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);
            foreach (var product in productsInRnge)
            {
                Console.WriteLine(product);
            }

            // 5. Get all products that are in stock (UnitsInStock > 0) and  belong to the "Condiments" category
            var inStockCondiments = Source.ProductList
                .Where(p => p.UnitsInStock > 0 && p.Category == "Condiments");
            foreach (var product in inStockCondiments)
            {
                Console.WriteLine(product);
            }

            // 6. Create a new anonymous type with three properties:
            //● Name → the product name
            //● Price → the unit price
            //● StockStatus → a string: "Available" if UnitsInStock > 0,
            //otherwise "Out of Stock"
            //● Print the result.
            var productInfo = Source.ProductList
               .Select(p => new
               {
                   Name = p.ProductName,
                   Price = p.UnitPrice,
                   StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
               });
            foreach (var product in productInfo)
            {
                Console.WriteLine(product);
            }

            // 7. Print each product's name along with its position (1-based) in the list. Expected format: 1.Chai, 2.Chang, etc.
            var productsWithPosition = Source.ProductList
                .Select((p, i) => $"{i + 1}.{p.ProductName}");
            foreach (var product in productsWithPosition)
            {
                Console.WriteLine(product);
            }
            // 8. Sort ProductList by Category ascending, then within each  category, sort by UnitPrice descending.
            var sortedByCategoryAndPrice = Source.ProductList
                .OrderBy(p => p.Category)
                .ThenByDescending(p => p.UnitPrice);
            foreach (var product in sortedByCategoryAndPrice)
            {
                Console.WriteLine(product);
            }

            //9. Get all products from the "Beverages" category, sorted by UnitsInStock descending. Print name and stock
            var beveragesInStock = Source.ProductList
                .Where(p => p.Category == "Beverages")
                .OrderByDescending(p => p.UnitsInStock)
                .Select(p => new { Name=p.ProductName,Stock= p.UnitsInStock });
            foreach (var product in beveragesInStock)
            {
                Console.WriteLine(product);
            }
            // 10. Using QUERY SYNTAX with a compound from clause, list   all orders placed in 1997 or later showing CustomerID and OrderDate.
            var recentOrders=
                from s in Source.CustomerList
                from o in s.Orders
                where o.OrderDate.Year >= 1997
                select new { s.CustomerID, o.OrderDate };
            foreach (var order in recentOrders)
            {
                Console.WriteLine(order);
            }

            // 11. Show position number alongside ProductName
             var productsWithIndex = Source.ProductList
                .Select((p, index) => $"{index + 1}. {p.ProductName}");
            foreach (var product in productsWithIndex)
            {
                Console.WriteLine(product);
            }

            // 12. Sort first by-word length and then by a case -insensitive sort of the words in an array.
            string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var sortedWords=Arr
                .OrderBy(w => w.Length)
                .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);
            foreach (var word in sortedWords)
            {
                Console.WriteLine(word);
            }

            // 13. Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.

            string[] Digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" ,"ten"};
            var filteredDigits = Digits
                .Where(d => d.Length > 1 && d[1] == 'i')
                .Reverse();
            foreach (var digit in filteredDigits)
            {
                Console.WriteLine(digit);
            }

        }
    }
}
