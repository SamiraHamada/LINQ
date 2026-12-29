using LINQ.DataSources;
using LINQ.Models;

namespace LINQ.Questions
{
    #region Q17 - First product with price > 500, null instead of exception
    public static class Q17FirstOver500
    {
        public static void Run()
        {
            Product? product = Source.ProductList.FirstOrDefault(p => p.UnitPrice > 500);

            Console.WriteLine(product?.ToString() ?? "null");
        }
    }
    #endregion
}
