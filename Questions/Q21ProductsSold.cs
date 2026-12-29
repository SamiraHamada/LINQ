using LINQ.DataSources;

namespace LINQ.Questions
{
    #region Q21 - Pair each product with a customer by position
    public static class Q21ProductsSold
    {
        public static void Run()
        {
            var sales = Source.ProductList.Zip(Source.CustomerList,
                (p, c) => $"{p.ProductName} sold to {c.CustomerName}");

            foreach (var sale in sales)
                Console.WriteLine(sale);
        }
    }
    #endregion
}
