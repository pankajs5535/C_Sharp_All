using System;
using System.Collections.Generic;
using System.Text;

namespace LeetCode.InterView_Special
{
    internal class Duplicates_In_Array
    {
        static void Main1(string[] args)
        {
            Console.WriteLine("========== Duplicate Elements in Array ==========");

            int[] numbers = { 4, 3, 2, 7, 8, 2, 3, 1 };

            List<int> duplicates = new List<int>();

            for (int i = 0; i < numbers.Length; i++)
            {
                // Get the original number and convert it into an index
                int index = Math.Abs(numbers[i]) - 1;

                // Check whether this number was already visited
                if (numbers[index] < 0)
                {
                    duplicates.Add(index + 1);
                }
                else
                {
                    // Mark the number as visited
                    numbers[index] = -numbers[index];
                }
            }

            Console.WriteLine("Duplicate elements are:");

            foreach (int num in duplicates)
            {
                Console.WriteLine(num);
            }
        }
    }
}