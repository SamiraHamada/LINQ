namespace LINQ.Questions
{
    #region Q14 - Countries in list1 but NOT in list2 (case-insensitive)
    public static class Q14CountryDifference
    {
        public static void Run()
        {
            string[] list1 = { "Germany", "France", "UK", "Spain" };
            string[] list2 = { "france", "SPAIN", "Italy" };
            var result = list1.Except(list2, StringComparer.OrdinalIgnoreCase);

            foreach (var country in result)
                Console.WriteLine(country);
        }
    }
    #endregion
}
