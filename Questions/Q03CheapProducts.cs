using LINQ.DataSources;

namespace LINQ.Questions
{
    #region Q03 - Take products while UnitPrice < 25 (ordered by price)
    public static class Q03CheapProducts
    {
        public static void Run()
        {
            var products = Source.ProductList.OrderBy(p => p.UnitPrice).TakeWhile(p => p.UnitPrice < 25);

            foreach (var product in products)
                Console.WriteLine(product);
        }
    }
    #endregion
}
