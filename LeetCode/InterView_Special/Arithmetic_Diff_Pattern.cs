using System;
using System.Collections.Generic;
using System.Text;

namespace LeetCode.InterView_Special
{
    public class Arithmetic_Diff_Pattern
    {
        public static void Main1(string[] args)
        {

            Console.WriteLine("========== Arithmetic Difference Pattern ==========");

            int[] numbers = { 1, 3, 7, 13 };

            // Find last difference
            int lastDifference = numbers[numbers.Length - 1] - numbers[numbers.Length - 2];

            // Increase difference by 2
            int nextDifference = lastDifference + 2;

            // Find next number
            int nextNumber = numbers[numbers.Length - 1] + nextDifference;

            Console.WriteLine("Next number is: " + nextNumber);
        }
    }
}


/*
Sample Input:
numbers = { 1, 3, 7, 13 }

Expected Output:
Next number is: 21


DRY RUN TABLE

+-------+--------+----------------+------------------+
| Step  | Value  | Calculation    | Result           |
+-------+--------+----------------+------------------+
| 1     | 1, 3   | 3 - 1          | Difference = 2   |
| 2     | 3, 7   | 7 - 3          | Difference = 4   |
| 3     | 7, 13  | 13 - 7         | Difference = 6   |
+-------+--------+----------------+------------------+


VARIABLE CALCULATION

+------------------+----------------------+--------+
| Variable         | Calculation          | Value  |
+------------------+----------------------+--------+
| lastDifference   | 13 - 7               | 6      |
| nextDifference   | 6 + 2                | 8      |
| nextNumber       | 13 + 8               | 21     |
+------------------+----------------------+--------+


FINAL OUTPUT

Next number is: 21
*/