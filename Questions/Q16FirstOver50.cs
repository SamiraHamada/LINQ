using LINQ.DataSources;

namespace LINQ.Questions
{
    #region Q16 - First product with price > 50
    public static class Q16FirstOver50
    {
        public static void Run()
        {
            var product = Source.ProductList.FirstOrDefault(p => p.UnitPrice > 50);

            if (product is not null)
                Console.WriteLine(product);
            else
                Console.WriteLine("Product not found");
        }
    }
    #endregion
}
