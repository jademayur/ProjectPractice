using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectPractice
{
    internal class SimpleIntrest
    {
        decimal p, r, t, si;

        internal void accept()
        {
            Console.WriteLine("Enter Principal Amount : ");
            p = Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine("Enter Rate of Interest : ");
            r = Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine("Enter Time Period in Years : ");
            t = Convert.ToDecimal(Console.ReadLine());
        }   

        internal void calculate()
        {
            si = (p * r * t) / 100;
            Console.WriteLine("Simple Interest = " + si);
        }
    }
}
