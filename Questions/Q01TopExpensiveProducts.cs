using LINQ.DataSources;

namespace LINQ.Questions
{
    #region Q01 - Top 3 most expensive products
    public static class Q01TopExpensiveProducts
    {
        public static void Run()
        {
            var products = Source.ProductList.OrderByDescending(p => p.UnitPrice).Take(3);

            foreach (var product in products)
                Console.WriteLine(product);
        }
    }
    #endregion
}
