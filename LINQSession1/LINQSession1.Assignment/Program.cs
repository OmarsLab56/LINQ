using static LINQ.DataSources.Source;
using LINQ.DataSources;
using LINQ.Models;


namespace LINQSession1.Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1

            //var products = ProductList.Where(p => p.Category == "Seafood");

            //foreach (var product in products)
            //{
            //    Console.WriteLine($"{product.ProductName} - {product.UnitPrice}");
            //}

            #endregion

            #region Q2

            //IEnumerable<string>? products = ProductList.Select(p => p.ProductName);

            //foreach (var productName in products)
            //{
            //    Console.WriteLine(productName);
            //}

            #endregion

            #region Q3

            //IOrderedEnumerable<Product>? products = ProductList.OrderBy<Product, decimal>(p => p.UnitPrice);


            //foreach (var product in products)
            //{
            //    Console.WriteLine($"{product.ProductName} - {product.UnitPrice}");
            //}

            #endregion

            #region Q4

            //var products = ProductList.Where( p => p.UnitPrice >=10 && p.UnitPrice <=30);

            //foreach (var item in products)
            //{
            //    Console.WriteLine($"{item.ProductName} - {item.UnitPrice}");
            //}

            #endregion

            #region Q5

            //var products = ProductList.Where(p => p.UnitsInStock > 0 && p.Category == "Condiments");

            //foreach (var item in products)
            //{
            //    Console.WriteLine($"{item.ProductName} - {item.UnitsInStock} - {item.Category}");
            //}

            #endregion

            #region Q6

            //var products = ProductList
            //    .Select(p => new { Name = p.ProductName, Price = p.UnitPrice, StockStatus = p.UnitsInStock > 0 ? "Available" : "OutofStock"});

            //foreach (var item in products)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Q7

            //var products = ProductList.Select((p, i) => new { Position = i + 1, p.ProductName });

            //foreach (var item in products)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Q8

            //var products = ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);

            //foreach (var item in products)
            //{
            //    Console.WriteLine($"{item.Category} - {item.UnitPrice}");
            //}

            #endregion

            #region Q9

            //var products = ProductList.Where(p => p.Category == "Beverages").
            //    OrderByDescending( p => p.UnitsInStock).
            //    Select(p => new { p.ProductName , p.UnitsInStock});

            //foreach (var item in products)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Q10 

            //var products = from c in CustomerList
            //               from o in c.Orders
            //               where o.OrderDate.Year >= 1997
            //               select new { c.CustomerID , o.OrderDate};

            //foreach (var item in products)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Q11

            //var products = ProductList.Select((p, i) => new { p.ProductName, Position = i });

            //foreach (var item in products)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Q12

            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var sortedWords = Arr.OrderBy(word => word.Length).ThenBy(word => word.ToLower());

            //foreach (var item in sortedWords)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
        }
    }
}
