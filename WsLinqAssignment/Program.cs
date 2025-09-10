using static LinqAssignment.ListGenerators;
namespace LinqAssignment
{
    class EqualityComparer : IEqualityComparer<string>
    {
        public bool Equals(string? x, string? y)
        {
            return Sort(x)== Sort(y);
        }

        public int GetHashCode(string obj)
        {
            return Sort(obj).GetHashCode();
        }


        string Sort(string obj)
        {
            var word = obj.ToCharArray();
            Array.Sort(word);
            return new string(word);
        }
    }
    class CustomComparer : IComparer<string>
    {
        public int Compare(string? x, string? y)
        {
            return string.Compare(x, y,StringComparison.OrdinalIgnoreCase);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {




            #region LINQ - Aggregate Operators

            //// 1. Get the total units in stock for each product category.
            //var totalUnits = from p in products
            //                 group p by p.Category into g
            //                 select new { Category = g.Key, TotalUnits = g.Sum(p => p.UnitsInStock) };

            //// 2. Get the cheapest price among each category's products
            //var cheapestPrice = from p in products
            //                    group p by p.Category into g
            //                    select new { Category = g.Key, Cheapest = g.Min(p => p.UnitPrice) };

            //// 3. Get the products with the cheapest price in each category (Use Let)
            //var cheapestProducts = from p in products
            //                       group p by p.Category into g
            //                       let minPrice = g.Min(p => p.UnitPrice)
            //                       from p2 in g
            //                       where p2.UnitPrice == minPrice
            //                       select new { Category = g.Key, Product = p2.ProductName, Price = p2.UnitPrice };

            //// 4. Get the most expensive price among each category's products.
            //var expensivePrice = from p in product
            //                     group p by p.Category into g
            //                     select new { Category = g.Key, MaxPrice = g.Max(p => p.UnitPrice) };

            //// 5. Get the products with the most expensive price in each category.
            //var expensiveProducts = from p in products
            //                        group p by p.Category into g
            //                        let maxPrice = g.Max(p => p.UnitPrice)
            //                        from p2 in g
            //                        where p2.UnitPrice == maxPrice
            //                        select new { Category = g.Key, Product = p2.ProductName, Price = p2.UnitPrice };

            //// 6. Get the average price of each category's products.
            //var avgPrice = from p in products
            //               group p by p.Category into g
            //               select new { Category = g.Key, Avg = g.Average(p => p.UnitPrice) };


            #endregion




            #region LINQ – Set Operators

            //// 1. Find the unique Category names from Product List
            //var uniqueCategories = products.Select(p => p.Category).Distinct();

            //// 2. Produce a Sequence containing the unique first letter from both product and customer names.
            //var firstLetters = products.Select(p => p.ProductName[0])
            //                   .Union(customers.Select(c => c.CompanyName[0]));

            //// 3. Create one sequence that contains the common first letter from both product and customer names.
            //var commonLetters = products.Select(p => p.ProductName[0])
            //                   .Intersect(customers.Select(c => c.CompanyName[0]));

            //// 4. Create one sequence that contains the first letters of product names that are not also first letters of customer names.
            //var productOnlyLetters = products.Select(p => p.ProductName[0])
            //                        .Except(customers.Select(c => c.CompanyName[0]));

            //// 5. Create one sequence that contains the last Three Characters in each name of all customers and products.
            //var lastThreeChars = products.Select(p => p.ProductName.Substring(p.ProductName.Length - 3))
            //                     .Concat(customers.Select(c => c.CompanyName.Substring(c.CompanyName.Length - 3)));


            #endregion

            #region LINQ – Partitioning Operators

            //// 1. Get the first 3 orders from customers in Washington
            //var first3Orders = (from c in customers
            //                    where c.Region == "WA"
            //                    from o in c.Orders
            //                    select o).Take(3);

            //// 2. Get all but the first 2 orders from customers in Washington.
            //var skip2Orders = (from c in customers
            //                   where c.Region == "WA"
            //                   from o in c.Orders
            //                   select o).Skip(2);

            //// 3. Return elements until number < position
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var takeWhileResult = numbers.TakeWhile((n, index) => n >= index);

            //// 4. Elements starting from first divisible by 3
            //var skipUntilDiv3 = numbers.SkipWhile(n => n % 3 != 0);

            //// 5. Elements starting from first element less than its position
            //var skipUntilLess = numbers.SkipWhile((n, index) => n >= index);

            #endregion


            #region LINQ – Quantifiers Operators

            //// 1. Any word contains 'ei'
            //string[] words = File.ReadAllLines("dictionary_english.txt");
            //var hasEi = words.Any(w => w.Contains("ei"));

            //// 2. Categories that have at least one product out of stock
            //var categoriesOutOfStock = from p in products
            //                           group p by p.Category into g
            //                           where g.Any(p => p.UnitsInStock == 0)
            //                           select g;

            //// 3. Categories that have all products in stock
            //var categoriesAllStock = from p in products
            //                         group p by p.Category into g
            //                         where g.All(p => p.UnitsInStock > 0)
            //                         select g;

            #endregion

            #region LINQ – Grouping Operators

            //// 1. Group numbers by remainder when divided by 5
            //List<int> numbers2 = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
            //var groupByRemainder = from n in numbers2
            //                       group n by n % 5 into g
            //                       select new { Remainder = g.Key, Numbers = g };

            //// 2. Group words by their first letter
            //var wordsGroup = from w in words
            //                 group w by w[0] into g
            //                 select g;

            //// 3. Group words by same characters
            //string[] Arr = { "from", "salt", "earn", "last", "near", "form" };
            //var groupByAnagram = Arr.GroupBy(w => new string(w.OrderBy(c => c).ToArray()));


            #endregion


        }
    }

}
