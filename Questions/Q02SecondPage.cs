using LINQ.DataSources;

namespace LINQ.Questions
{
    #region Q02 - Page 2 of products (page size = 5)
    public static class Q02SecondPage
    {
        public static void Run()
        {
            int pageNumber = 2;
            int pageSize = 5;
            var page = Source.ProductList.Skip((pageNumber - 1) * pageSize).Take(pageSize);

            foreach (var product in page)
                Console.WriteLine(product);
        }
    }
    #endregion
}
