using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectPractice
{
    internal class ReverseString
    {
        internal void RevString(char[] str)
        {           
            int left=0, right = str.Length -1;
            
            while (left < right)
            {
                char temp = str[left];
                str[left] = str[right];
                str[right] = temp;
                left++;
                right--;
            }
            Console.WriteLine("Reverse of the string is : " + new string(str));
        }
    }
}
