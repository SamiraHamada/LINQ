using LINQ.DataSources;

namespace LINQ.Questions
{
    #region Q10 - Total units in stock
    public static class Q10TotalUnitsInStock
    {
        public static void Run()
        {
            int totalUnits = Source.ProductList.Sum(p => p.UnitsInStock);

            Console.WriteLine($"Total units in stock: {totalUnits}");
        }
    }
    #endregion
}
