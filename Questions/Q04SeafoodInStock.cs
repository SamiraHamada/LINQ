using LINQ.DataSources;

namespace LINQ.Questions
{
    #region Q04 - Are ALL Seafood products in stock?
    public static class Q04SeafoodInStock
    {
        public static void Run()
        {
            bool allInStock = Source.ProductList.Where(p => p.Category == "Seafood").All(p => p.UnitsInStock > 0);

            Console.WriteLine($"All Seafood products in stock: {allInStock}");
        }
    }
    #endregion
}
