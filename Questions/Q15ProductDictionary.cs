using LINQ.DataSources;
using LINQ.Models;

namespace LINQ.Questions
{
    #region Q15 - Dictionary keyed by ProductID, get ID = 18
    public static class Q15ProductDictionary
    {
        public static void Run()
        {
            Dictionary<int, Product> products = Source.ProductList.ToDictionary(p => p.ProductID);

            if (products.TryGetValue(18, out Product? product))
                Console.WriteLine(product);
            else
                Console.WriteLine("Product not found");
        }
    }
    #endregion
}
