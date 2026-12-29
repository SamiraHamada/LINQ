using LINQ.DataSources;

namespace LINQ.Questions
{
    #region Q11 - Cheapest and most expensive prices
    public static class Q11PriceRange
    {
        public static void Run()
        {
            decimal cheapest = Source.ProductList.Min(p => p.UnitPrice);
            decimal mostExpensive = Source.ProductList.Max(p => p.UnitPrice);

            Console.WriteLine($"Cheapest: {cheapest}");
            Console.WriteLine($"Most expensive: {mostExpensive}");
        }
    }
    #endregion
}
