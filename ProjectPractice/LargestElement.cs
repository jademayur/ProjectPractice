using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectPractice
{
    internal class LargestElement
    {
        internal void FindLargestElement()
        {
            int[] array = { 5, 2, 9, 1, 5, 6 };
            int largest = array[0];
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] > largest)
                {
                    largest = array[i];
                }
            }
            Console.WriteLine("The largest element in the array is: " + largest);
        }

        internal void FindSmallestElement()
        {
            int[] array = { 5, 2, 9, 1, 5, 6 };
            int smallest = array[0];
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] < smallest)
                {
                    smallest = array[i];
                }
            }
            Console.WriteLine("The smallest element in the array is: " + smallest);
        }

        internal void findSencondLargestElement()
        {
            int[] array = { 5, 2, 9, 1, 5, 6 };
            int largest = array[0];
            int secondLargest = array[0];

            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] > largest)
                {
                    secondLargest = largest;
                    largest = array[i];
                }
                else if (array[i] > secondLargest && array[i] != largest)
                {
                    secondLargest = array[i];
                }
            }

            Console.WriteLine("The second largest element in the array is: " + secondLargest);
        }

        internal void reverseArray()
        {
            int[] array = { 5, 2, 9, 1, 5, 6 };
            int start = 0;
            int end = array.Length - 1;
            while (start < end)
            {
                // Swap elements at start and end
                int temp = array[start];
                array[start] = array[end];
                array[end] = temp;
                start++;
                end--;
            }
            Console.WriteLine("The reversed array is: " + string.Join(", ", array));
        }  
        
        internal void CheckArrayIsSorted()
        {
            int[] array = { 1, 2, 3, 4, 5 };
            bool isSorted = true;
            for (int i = 0; i < array.Length - 1; i++)
            {
                if (array[i] > array[i + 1])
                {
                    isSorted = false;
                    break;
                }
            }
            if (isSorted)
            {
                Console.WriteLine("The array is sorted in ascending order.");
            }
            else
            {
                Console.WriteLine("The array is not sorted in ascending order.");
            }
        }
    }
}
