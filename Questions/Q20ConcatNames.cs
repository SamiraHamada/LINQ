using LINQ.DataSources;

namespace LINQ.Questions
{
    #region Q20 - First 3 product names + first 3 customer names
    public static class Q20ConcatNames
    {
        public static void Run()
        {
            var names = Source.ProductList.Take(3).Select(p => p.ProductName)
                .Concat(Source.CustomerList.Take(3).Select(c => c.CustomerName));

            foreach (var name in names)
                Console.WriteLine(name);
        }
    }
    #endregion
}
