namespace LINQ.Questions
{
    #region Q18 - Multiplication table row for 7
    public static class Q18MultiplicationRow
    {
        public static void Run()
        {
            var row = Enumerable.Range(1, 10).Select(i => $"7 x {i} = {7 * i}");

            foreach (var line in row)
                Console.WriteLine(line);
        }
    }
    #endregion
}
