using LINQ.DataSources;

namespace LINQ.Questions
{
    #region Q06 - Group products by Category with product count
    public static class Q06CategoryCounts
    {
        public static void Run()
        {
            var groups = Source.ProductList.GroupBy(p => p.Category);

            foreach (var group in groups)
                Console.WriteLine($"{group.Key}: {group.Count()}");
        }
    }
    #endregion
}
