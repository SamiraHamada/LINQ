namespace LINQ.Questions
{
    #region Q05 - Does the ID list contain 9?
    public static class Q05ContainsId
    {
        public static void Run()
        {
            int[] ids = { 3, 9, 13, 18 };
            bool containsNine = ids.Contains(9);

            Console.WriteLine($"Contains 9: {containsNine}");
        }
    }
    #endregion
}
