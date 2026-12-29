using LINQ.DataSources;

namespace LINQ.Questions
{
    #region Q08 - Categories with MORE THAN 3 products
    public static class Q08LargeCategories
    {
        public static void Run()
        {
            var categories = Source.ProductList.GroupBy(p => p.Category)
                .Where(g => g.Count() > 3)
                .Select(g => g.Key);

            foreach (var category in categories)
                Console.WriteLine(category);
        }
    }
    #endregion
}
