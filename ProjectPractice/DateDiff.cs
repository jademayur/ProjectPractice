using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectPractice
{
    internal class DateDiff
    {
        public void DateDifference()
        {
            String date1 = "21021989";
            String date2 = "12011997";

            int d1 = Convert.ToInt32(date1);
            int d2 = Convert.ToInt32(date2);

            int y1 = d1 % 10000;
            int y2 = d2 % 10000;

            Console.WriteLine($"The difference between {y2} and {y1} is {y2 - y1} years.");


        }
    }
}
