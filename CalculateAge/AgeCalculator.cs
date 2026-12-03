using System;

namespace CalculateAge
{
    public static class AgeCalculator
    {
        public static int CalculateYears(DateTime birthdate)
        {
            TimeSpan difference = DateTime.Today - birthdate;
            int age = (int)(difference.TotalDays / 365.25);
            return age;
        }
    }
}