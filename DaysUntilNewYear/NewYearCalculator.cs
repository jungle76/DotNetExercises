using System;

namespace DaysUntilNewYear
{
    public static class NewYearCalculator
    {
        public static DateTime GetNextNewYear()
        {
            DateTime today = DateTime.Today;
            return new DateTime(today.Year + 1, 1, 1);
        }

        public static int GetRemainingDays()
        {
            DateTime today = DateTime.Today;
            DateTime nextNewYear = GetNextNewYear();
            return (nextNewYear - today).Days;
        }

        public static TimeSpan GetExactRemainingTime()
        {
            DateTime nextNewYear = GetNextNewYear();
            TimeSpan remaining = nextNewYear - DateTime.Now;
            return remaining.TotalSeconds > 0 ? remaining : TimeSpan.Zero;
        }
    }
}