using System;
using System.Collections.Generic;
using System.Linq;

public class Product
{
    public string ProductName { get; set; }
    public string Category { get; set; }
    public decimal UnitPrice { get; set; }
    public int UnitsInStock { get; set; }
}

public class Order
{
    public DateTime OrderDate { get; set; }
}

public class Customer
{
    public string CustomerID { get; set; }
    public List<Order> Orders { get; set; }
}
public static class SampleData
{
    public static List<Product> ProductList => new List<Product>
    {
        new Product { ProductName = "Chai",            Category = "Beverages",   UnitPrice = 18.00m,  UnitsInStock = 39 },
        new Product { ProductName = "Chang",           Category = "Beverages",   UnitPrice = 19.00m,  UnitsInStock = 17 },
        new Product { ProductName = "Aniseed Syrup",   Category = "Condiments",  UnitPrice = 10.00m,  UnitsInStock = 13 },
        new Product { ProductName = "Chef Anton's",    Category = "Condiments",  UnitPrice = 22.00m,  UnitsInStock = 0  },
        new Product { ProductName = "Grandma's",       Category = "Condiments",  UnitPrice = 25.00m,  UnitsInStock = 120},
        new Product { ProductName = "Northwoods Syrup",Category = "Condiments",  UnitPrice = 40.00m,  UnitsInStock = 6  },
        new Product { ProductName = "Ikura",           Category = "Seafood",     UnitPrice = 31.00m,  UnitsInStock = 31 },
        new Product { ProductName = "Konbu",           Category = "Seafood",     UnitPrice = 6.00m,   UnitsInStock = 24 },
        new Product { ProductName = "Tofu",            Category = "Produce",     UnitPrice = 23.25m,  UnitsInStock = 0  },
        new Product { ProductName = "Genen Shouyu",    Category = "Condiments",  UnitPrice = 15.50m,  UnitsInStock = 39 },
        new Product { ProductName = "Pavlova",         Category = "Confections", UnitPrice = 17.45m,  UnitsInStock = 29 },
        new Product { ProductName = "Tunnbröd",        Category = "Grains",      UnitPrice = 9.00m,   UnitsInStock = 61 },
        new Product { ProductName = "Carnarvon Tigers",Category = "Seafood",     UnitPrice = 62.50m,  UnitsInStock = 42 },
        new Product { ProductName = "Teatime Biscuits",Category = "Confections", UnitPrice = 9.20m,   UnitsInStock = 25 },
        new Product { ProductName = "Sir Rodney's",    Category = "Confections", UnitPrice = 64.80m,  UnitsInStock = 40 },
    };

    public static List<Customer> Customers => new List<Customer>
    {
        new Customer { CustomerID = "ALFKI", Orders = new List<Order>
        {
            new Order { OrderDate = new DateTime(1997, 8, 25) },
            new Order { OrderDate = new DateTime(1998, 1, 15) }
        }},
        new Customer { CustomerID = "BONAP", Orders = new List<Order>
        {
            new Order { OrderDate = new DateTime(1995, 3, 10) },
            new Order { OrderDate = new DateTime(1997, 11, 22) }
        }},
        new Customer { CustomerID = "CENTC", Orders = new List<Order>
        {
            new Order { OrderDate = new DateTime(1996, 6, 5) }
        }},
    };
}


class Program
{
    static void Main()
    {
        var products = SampleData.ProductList;
        var customers = SampleData.Customers;

        // Problem 1 
        Console.WriteLine(" Problem 1: Seafood Products");

        var seafood = products
            .Where(p => p.Category == "Seafood")
            .ToList();

        seafood.ForEach(p =>
            Console.WriteLine($"  Name: {p.ProductName}, Price: {p.UnitPrice:C}"));

        // Problem 2 
        Console.WriteLine("\n Problem 2: Product Names Only");

        var names = products
            .Select(p => p.ProductName)
            .ToList();

        names.ForEach(name => Console.WriteLine($"  {name}"));

        // Problem 3 
     
        Console.WriteLine("\n=== Problem 3: Sorted by UnitPrice (Ascending) ===");

        var sortedByPrice = products
            .OrderBy(p => p.UnitPrice)
            .ToList();

        sortedByPrice.ForEach(p =>
            Console.WriteLine($"  {p.ProductName}: {p.UnitPrice:C}"));

        //  Problem 4 
        Console.WriteLine("\n=== Problem 4: UnitPrice Between 10 and 30 ===");

        var priceRange = products
            .Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30)
            .ToList();

        priceRange.ForEach(p =>
            Console.WriteLine($"  {p.ProductName}: {p.UnitPrice:C}"));

        //  Problem 5 
        Console.WriteLine("\n=== Problem 5: In-Stock Condiments ===");

        var condimentsInStock = products
            .Where(p => p.UnitsInStock > 0 && p.Category == "Condiments")
            .ToList();

        condimentsInStock.ForEach(p =>
            Console.WriteLine($"  {p.ProductName}: {p.UnitsInStock} units in stock"));

        //  Problem 6
        Console.WriteLine("\n=== Problem 6: Anonymous Type with StockStatus ===");

        var stockInfo = products
            .Select(p => new
            {
                Name = p.ProductName,
                Price = p.UnitPrice,
                StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
            })
            .ToList();

        stockInfo.ForEach(p =>
            Console.WriteLine($"  {p.Name} | {p.Price:C} | {p.StockStatus}"));

        // Problem 7 
   
        Console.WriteLine("\n=== Problem 7: Products with Position ===");

        var withPosition = products
            .Select((p, i) => $"{i + 1}. {p.ProductName}")
            .ToList();

        withPosition.ForEach(Console.WriteLine);

        // Problem 8 
     
        Console.WriteLine("\n=== Problem 8: Category Asc, then UnitPrice Desc ===");

        var multiSorted = products
            .OrderBy(p => p.Category)
            .ThenByDescending(p => p.UnitPrice)
            .ToList();

        multiSorted.ForEach(p =>
            Console.WriteLine($"  [{p.Category}] {p.ProductName}: {p.UnitPrice:C}"));

        // Problem 9 

        Console.WriteLine("\n=== Problem 9: Beverages by Stock (Desc) ===");

        var beverages = products
            .Where(p => p.Category == "Beverages")
            .OrderByDescending(p => p.UnitsInStock)
            .ToList();

        beverages.ForEach(p =>
            Console.WriteLine($"  {p.ProductName}: {p.UnitsInStock} units"));

        // Problem 10

        Console.WriteLine("\n=== Problem 10: Orders from 1997 or Later (Query Syntax) ===");

        var lateOrders =
            from c in customers
            from o in c.Orders
            where o.OrderDate.Year >= 1997
            select new
            {
                c.CustomerID,
                o.OrderDate
            };

        foreach (var order in lateOrders)
            Console.WriteLine($"  Customer: {order.CustomerID}, Date: {order.OrderDate:d}");

        // Problem 11 
   
        Console.WriteLine("\n=== Problem 11: Position + ProductName ===");

        products
            .Select((p, index) => new
            {
                Position = index + 1,
                p.ProductName
            })
            .ToList()
            .ForEach(x =>
                Console.WriteLine($"  {x.Position}. {x.ProductName}"));

        // Problem 12 
     
        Console.WriteLine("\n=== Problem 12: Sort by Length then Alphabetically (Case-Insensitive) ===");

        string[] arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

        var sortedWords = arr
            .OrderBy(w => w.Length)
            .ThenBy(w => w, StringComparer.OrdinalIgnoreCase)
            .ToList();

        sortedWords.ForEach(w => Console.WriteLine($"  {w}"));

        // Problem 13 
        Console.WriteLine("\n=== Problem 13: Digits with 2nd Letter 'i', Reversed ===");

        string[] digits =
        {
            "zero", "one", "two", "three", "four",
            "five", "six", "seven", "eight", "nine"
        };

        var secondLetterI = digits
            .Select((d, i) => new { Word = d, Index = i })
            .Where(x => x.Word.Length >= 2 && x.Word[1] == 'i')
            .OrderByDescending(x => x.Index)   
            .Select(x => x.Word)
            .ToList();

        secondLetterI.ForEach(w => Console.WriteLine($"  {w}"));

        Console.WriteLine("\nDone.");
    }
}