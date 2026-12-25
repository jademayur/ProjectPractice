using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectPractice
{
    internal class Datatype
    {
        public void PDatatypeFun()
        {
            int a = 10; //4 byte
            byte b = 20; //1 byte
            float c = 20.5f; //4 byte
            double d = 30.123456789; //8 byte
            char e = 'A'; //2 byte
            string f = "Hello, World!"; // variable length
            bool g = true; //1 byte
            Console.WriteLine("Integer: " + a);
            Console.WriteLine("Float: " + b);
            Console.WriteLine("Double: " + c);
            Console.WriteLine("Character: " + d);
            Console.WriteLine("String: " + e);
            Console.WriteLine("Boolean: " + f);
        }

        public void DDatatypeFun()
        {
            Int16 a = 10; //2 byte
            Int32 b = 20; //4 byte
            Int64 c = 30; //8 byte
            Byte d = 40; //1 byte
            Double e = 50.123456789; //8 byte
            Char f = 'B'; //2 byte
            Boolean g = false; //1 byte
            String h = "Hello, C#!"; // variable length
            Console.WriteLine("Int16: " + a);
            Console.WriteLine("Int32: " + b);
            Console.WriteLine("Int64: " + c);
            Console.WriteLine("Byte: " + d);
            Console.WriteLine("Double: " + e);
            Console.WriteLine("Character: " + f);
            Console.WriteLine("Boolean: " + g);
            Console.WriteLine("String: " + h);
        }
    }
}
