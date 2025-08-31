using ASSLINQ;
using static ASSLINQ.ListGenerators;
using System.ComponentModel;
using System.Security.Cryptography;

namespace Quiz3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question01
            //Question01: Write a C# generic method Swap<T>(ref T a, ref T b) that exchanges the values of two variables of any type T. Demonstrate its usage with at least two different data types (e.g., int and string).
            int x = 5, y = 10;
            Console.WriteLine($"Before Swap: x = {x}, y = {y}");
            Helper.swap<int>(ref x, ref y);
            Console.WriteLine($"After Swap: x = {x}, y = {y}");
            string str = "Hello", str2 = "Soher";
            Console.WriteLine($"Before Swap: str1 = {str}, str2 = {str2}");
            Helper.swap<string>(ref str, ref str2);
            Console.WriteLine($"After Swap: str1 = {str}, str2 = {str2}");
            #endregion

            #region Question02
            #region Q1
            //Write a LINQ query to return the average unit price of products for each category, ordered by the average price in descending order.
            var prodects = from p in ProductList
                           group p by p.Category into g
                           select new
                           {
                               Category = g.Key,
                               AveragePrice = g.Average(p => p.UnitPrice)
                           } into result
                           orderby result.AveragePrice descending
                           select result;

            foreach (var item in prodects)
            {
                Console.WriteLine($"Category: {item.Category}, Average Price: {item.AveragePrice}");
            }

            #endregion

            #region Q2
            //Write a LINQ query to return the top 5 most expensive products from the Seafood category.
            var top5mostexpensiveproducts = (from p in ProductList
                                        where p.Category == "Seafood"
                                        orderby p.UnitPrice descending
                                        select p).Take(5);
            foreach (var item in top5mostexpensiveproducts)
            {
                Console.WriteLine($"Product: {item.ProductName}, Price: {item.UnitPrice}");
            }
            #endregion

            #region Q3
            //Write a LINQ query to get a list of all customers along with the total amount of their orders, ordered from the highest spender to the lowest.
            var customersTotalOrders = from c in CustomerList
                                       select new
                                       {
                                           Customer = c,
                                           TotalOrderAmount = c.Orders.Sum(o => o.Total)
                                       } into result
                                       orderby result.TotalOrderAmount descending
                                       select result;

            foreach (var item in customersTotalOrders)
            {
                Console.WriteLine($"Customer: {item.Customer.CustomerName}, Total Order Amount: {item.TotalOrderAmount}");
            }
            #endregion

            #region Q4
            //Write a LINQ query to list the names of all products that are out of stock, ordered alphabetically
            var outOfStockProducts = from p in ProductList
                                     where p.UnitsInStock == 0
                                     orderby p.ProductName
                                     select p.ProductName;

            foreach (var item in outOfStockProducts)
            {
                Console.WriteLine($"Out of Stock Product: {item}");
            }
            #endregion

            #region Q5
            //Write a LINQ query to get the names of customers who placed more than 10 orders.
            //query syntax
          var customerWithMoreThan10Orders = CustomerList
                                            .Where(c => c.Orders.Count() > 10)
                                            .Select(c => c.CustomerName);

            foreach (var item in customerWithMoreThan10Orders)
            {
                Console.WriteLine($"Customer with more than 10 orders: {item}");
            }


            #endregion

            #region Q6
            //-Write a LINQ query to find all products in ProductList that belong to the category "Condiments".
            var condimentsProducts = from p in ProductList
                                     where p.Category == "Condiments"
                                     select p;

            foreach (var item in condimentsProducts)
            {
                Console.WriteLine($"Condiments Product: {item.ProductName}");
            }
            #endregion

            #region Q7
            //Write a LINQ query to return all Products whose Product name starts with"C".
            var productsStartingWithC = from p in ProductList
                                        where p.ProductName.StartsWith("C")
                                        select p;
            foreach (var item in productsStartingWithC)
            {
                Console.WriteLine($"Product starting with C: {item.ProductName}");
            }

            #endregion

            #region Q8
            //Write a LINQ query to find all customers who have at least one order with a Total amount greater than $300.
            var customersWithLargeOrders = from c in CustomerList
                                           where c.Orders.Any(o => o.Total > 300)
                                           select c;
            foreach (var item in customersWithLargeOrders)
            {
                Console.WriteLine($"Customer with order > $300: {item.CustomerName}");
            }
            #endregion
            #endregion
        }
    }
    }