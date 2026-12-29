namespace LINQ.Questions
{
    #region Q13 - IDs in setA but NOT in setB
    public static class Q13SetDifference
    {
        public static void Run()
        {
            int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            int[] setB = { 3, 6, 9, 12, 15, 13 };
            var result = setA.Except(setB);

            foreach (var id in result)
                Console.WriteLine(id);
        }
    }
    #endregion
}
