using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectPractice
{
    internal class Array_Insert_Element
    {
        public void InsertElement()
        {
            int[] array = { 1, 2, 3, 4, 5 };

            int elementToInsert = 10;
            int position = 2; // Insert at index 2


            // Create a new array with one extra space
            int[] newArray = new int[array.Length + 1];
            // Copy elements before the position
            for (int i = 0; i < position; i++)
            {
                newArray[i] = array[i];
            }
            // Insert the new element
            newArray[position] = elementToInsert;
            // Copy the remaining elements
            for (int i = position; i < array.Length; i++)
            {
                newArray[i + 1] = array[i];
            }
            Console.WriteLine("Array after insertion:");
            foreach (var item in newArray)
            {
                Console.Write(item + " ");
            }
            //===============================================================
            // Insert an element at the end of the array
            int elementToInsertAtEnd = 20;
            // Create a new array with one extra space
            int[] newArrayAtEnd = new int[newArray.Length + 1];
            // Copy all elements from the original array
            for (int i = 0; i < newArray.Length; i++)
            {
                newArrayAtEnd[i] = newArray[i];
            }
            newArrayAtEnd[newArrayAtEnd.Length - 1] = elementToInsertAtEnd;
            Console.WriteLine("Array after insertion at the end:");
            foreach (var item in newArrayAtEnd)
            {
                Console.Write(item + " ");
            }

            //===============================================================
            // Insert an element at the beginning of the array
            int elementToInsertAtBeginning = 30;
            // Create a new array with one extra space
            int[] newArrayAtBeginning = new int[newArrayAtEnd.Length + 1];
            // Insert the new element at the beginning
            newArrayAtBeginning[0] = elementToInsertAtBeginning;
            // Copy the remaining elements
            for (int i = 0; i < newArrayAtEnd.Length; i++)
            {
                newArrayAtBeginning[i + 1] = newArrayAtEnd[i];
            }
            Console.WriteLine("Array after insertion at the beginning:");
            foreach (var item in newArrayAtBeginning)
            {
                Console.Write(item + " ");
            }
        }
    }
}
