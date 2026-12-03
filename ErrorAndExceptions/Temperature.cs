using System;
using System.Collections.Generic;
using System.Text;

namespace ErrorAndExceptions
{
    public class Temperature
    {
        public double temp;

        public void DisplayTemp()
        {
            if (temp != 0)
            {
                Console.WriteLine(temp);
            }
            else
            {
                throw new TempisZeroException("Temperature is zero!");
            }
        }
    }

    public class TempisZeroException : Exception
    {
        public TempisZeroException(string message) : base(message)
        {
        }
    }
}