using System;
using System.Collections.Generic;
using System.Linq;

namespace LINQ_1
{
    class Program
    {
        static void Main(string[] args)
        {
            var ProductList = ListGenerators.ProductList;
            var OrderList = ListGenerators.OrderList;

            var seafoodProducts = ProductList
                .Where(p => p.Category == "Seafood");

            foreach (var p in seafoodProducts)
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");

            Console.WriteLine("=================================");

            var productNames = ProductList
                .Select(p => p.ProductName);

            foreach (var name in productNames)
                Console.WriteLine(name);

            Console.WriteLine("=================================");

            var sortedByPrice = ProductList
                .OrderBy(p => p.UnitPrice);

            foreach (var p in sortedByPrice)
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");

            Console.WriteLine("=================================");

            var midRangeProducts = ProductList
                .Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);

            foreach (var p in midRangeProducts)
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");

            Console.WriteLine("=================================");

            var condimentsInStock = ProductList
                .Where(p => p.UnitsInStock > 0 && p.Category == "Condiments");

            foreach (var p in condimentsInStock)
                Console.WriteLine($"{p.ProductName} - Stock: {p.UnitsInStock}");

            Console.WriteLine("=================================");

            var productStatus = ProductList
                .Select(p => new
                {
                    Name = p.ProductName,
                    Price = p.UnitPrice,
                    StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
                });

            foreach (var p in productStatus)
                Console.WriteLine($"{p.Name} - {p.Price} - {p.StockStatus}");

            Console.WriteLine("=================================");

            var indexedProducts = ProductList
                .Select((p, index) => new
                {
                    Index = index + 1,
                    Name = p.ProductName
                });

            foreach (var p in indexedProducts)
                Console.WriteLine($"{p.Index}. {p.Name}");

            Console.WriteLine("=================================");

            var sortedComplex = ProductList
                .OrderBy(p => p.Category)
                .ThenByDescending(p => p.UnitPrice);

            foreach (var p in sortedComplex)
                Console.WriteLine($"{p.Category} - {p.ProductName} - {p.UnitPrice}");

            Console.WriteLine("=================================");

            var beverages = ProductList
                .Where(p => p.Category == "Beverages")
                .OrderByDescending(p => p.UnitsInStock);

            foreach (var p in beverages)
                Console.WriteLine($"{p.ProductName} - Stock: {p.UnitsInStock}");

            Console.WriteLine("=================================");

            var orders1997 =
                from c in OrderList
                from o in c.Orders
                where o.OrderDate.Year >= 1997
                select new
                {
                    c.CustomerID,
                    o.OrderDate
                };

            foreach (var o in orders1997)
                Console.WriteLine($"{o.CustomerID} - {o.OrderDate}");

            Console.WriteLine("=================================");

            var posProducts = ProductList
                .Select((p, index) => new
                {
                    Position = index + 1,
                    Name = p.ProductName
                });

            foreach (var p in posProducts)
                Console.WriteLine($"{p.Position} - {p.Name}");

            Console.WriteLine("=================================");

            string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            var sortedWords = Arr
                .OrderBy(w => w.Length)
                .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

            foreach (var word in sortedWords)
                Console.WriteLine(word);

            Console.WriteLine("=================================");

            string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            var result = digits
                .Where(d => d.Length > 1 && d[1] == 'i')
                .Reverse();

            foreach (var d in result)
                Console.WriteLine(d);
        }
    }
}