namespace LINQ.Questions
{
    #region Q19 - Even numbers between 1 and 30
    public static class Q19EvenNumbers
    {
        public static void Run()
        {
            var evens = Enumerable.Range(1, 30).Where(n => n % 2 == 0);

            foreach (var number in evens)
                Console.WriteLine(number);
        }
    }
    #endregion
}
