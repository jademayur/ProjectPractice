using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectPractice
{
    internal class SumOfDigit
    {
       public void SumOfDigits()
        {
            int number = 12345;
            int sum = 0;
            while (number > 0)
            {
                sum += number % 10; // Add the last digit to sum
                number /= 10; // Remove the last digit
            }
            Console.WriteLine("The sum of the digits is: " + sum);
        }

    }
}
