using System;
using System.Collections.Generic;

namespace LINQ_1
{
    public static class ListGenerators
    {
        public static List<Product> ProductList = new List<Product>()
        {
            new Product { ProductID = 1, ProductName = "Chai", Category = "Beverages", UnitPrice = 18, UnitsInStock = 39 },
            new Product { ProductID = 2, ProductName = "Chang", Category = "Beverages", UnitPrice = 19, UnitsInStock = 17 },
            new Product { ProductID = 3, ProductName = "Aniseed Syrup", Category = "Condiments", UnitPrice = 10, UnitsInStock = 13 },
            new Product { ProductID = 4, ProductName = "Chef Anton", Category = "Condiments", UnitPrice = 22, UnitsInStock = 0 },
            new Product { ProductID = 5, ProductName = "Ikura", Category = "Seafood", UnitPrice = 31, UnitsInStock = 20 },
            new Product { ProductID = 6, ProductName = "Konbu", Category = "Seafood", UnitPrice = 6, UnitsInStock = 0 }
        };

        public static List<Customer> OrderList = new List<Customer>()
        {
            new Customer
            {
                CustomerID = "ALFKI",
                Orders = new List<Order>()
                {
                    new Order { OrderID = 1, OrderDate = new DateTime(1997, 5, 6) },
                    new Order { OrderID = 2, OrderDate = new DateTime(1998, 3, 15) }
                }
            },
            new Customer
            {
                CustomerID = "BONAP",
                Orders = new List<Order>()
                {
                    new Order { OrderID = 3, OrderDate = new DateTime(1996, 7, 10) }
                }
            }
        };
    }

    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }
        public decimal UnitPrice { get; set; }
        public int UnitsInStock { get; set; }
    }

    public class Customer
    {
        public string CustomerID { get; set; }
        public List<Order> Orders { get; set; }
    }

    public class Order
    {
        public int OrderID { get; set; }
        public DateTime OrderDate { get; set; }
    }
}