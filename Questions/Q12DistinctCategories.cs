using LINQ.DataSources;

namespace LINQ.Questions
{
    #region Q12 - Distinct product categories
    public static class Q12DistinctCategories
    {
        public static void Run()
        {
            var categories = Source.ProductList.Select(p => p.Category).Distinct();

            foreach (var category in categories)
                Console.WriteLine(category);
        }
    }
    #endregion
}
