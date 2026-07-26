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

            #region Q8-Wrong

            //var products = ProductList.OrderBy(p => p.Category).OrderByDescending(p => p.UnitPrice);

            //foreach (var product in products)
            //{
            //    Console.WriteLine($"{product.Category} - {product.UnitPrice}");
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

           
            #endregion





            
        }
    }
}
