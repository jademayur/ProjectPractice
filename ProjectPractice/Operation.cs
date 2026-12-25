using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectPractice
{
    internal class Operation
    {
        //int a = 10, b = 20, c;
        int a, b, c;
        internal void accept()
        {
            Console.WriteLine("Enter First Number : ");
            a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Second Number : ");
            b = Convert.ToInt32(Console.ReadLine());
        }

        internal void add()
        {
            c = a + b;
            Console.WriteLine("A + B = " + c);
        }
        internal void sub()
        {
            c = a - b;
            Console.WriteLine("A - B = " + c);
        }
        internal void mul()
        {
            c = a * b;
            Console.WriteLine("A * B = " + c);
        }
        internal void div()
        {
            c = a / b;
            Console.WriteLine("A / B = " + c);
        }
    }
}
