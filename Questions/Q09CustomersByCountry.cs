using LINQ.DataSources;

namespace LINQ.Questions
{
    #region Q09 - Query syntax: { Country, Count, TotalOrderValue }
    public static class Q09CustomersByCountry
    {
        public static void Run()
        {
            var countries = from customer in Source.CustomerList
                            group customer by customer.Country into g
                            select new
                            {
                                Country = g.Key,
                                Count = g.Count(),
                                TotalOrderValue = g.Sum(c => c.Orders.Sum(o => o.Total))
                            };

            foreach (var country in countries)
                Console.WriteLine(country);
        }
    }
    #endregion
}
