using LINQ.DataSources;

namespace LINQ.Questions
{
    #region Q07 - Group by Category, project product names only
    public static class Q07ProductNamesPerCategory
    {
        public static void Run()
        {
            var groups = Source.ProductList.GroupBy(p => p.Category, p => p.ProductName);

            foreach (var group in groups)
            {
                Console.WriteLine($"{group.Key}:");

                foreach (var name in group)
                    Console.WriteLine($"   {name}");
            }
        }
    }
    #endregion
}
