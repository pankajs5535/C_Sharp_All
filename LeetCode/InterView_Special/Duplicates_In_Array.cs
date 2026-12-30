using System;
using System.Collections.Generic;
using System.Text;
using System.Timers;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LeetCode.InterView_Special
{
    internal class Duplicates_In_Array
    {
        static void Main1(string[] args)
        {
            Console.WriteLine("========== Duplicate Elements in Array ==========");

            int[] arr = { 4, 3, 2, 7, 8, 2, 3, 1 };

            List<int> duplicates = new List<int>();

            for (int i = 0; i < arr.Length; i++)
            {
                // Get the original number and convert it into an index
                // Why Math.Abs()? 
                // Because we are changing array values to negative numbers to mark visited elements.We need the original positive number to calculate its index.
                int index = Math.Abs(arr[i]) - 1;

                // Check whether this number was already visited
                if (arr[index] < 0)
                {
                    duplicates.Add(index + 1);
                }
                else
                {
                    // Mark the number as visited
                    arr[index] = -arr[index];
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

/*
 


+---+--------+-------------+-------------------+-------+-----------+-------------------+------+------+
| i | Length | arr[i]      | Math.Abs(arr[i])-1 | index | arr[index]| if (arr[index]<0) | else | num  |
+---+--------+-------------+-------------------+-------+-----------+-------------------+------+------+
| 0 |   8    | arr[0] = 4  |       4-1         |   3   |     7     |       False       | -7   |  -   |
| 1 |   8    | arr[1] = 3  |       3-1         |   2   |     2     |       False       | -2   |  -   |
| 2 |   8    | arr[2] = -2 |       2-1         |   1   |     3     |       False       | -3   |  -   |
| 3 |   8    | arr[3] = -7 |       7-1         |   6   |     3     |       False       | -3   |  -   |
| 4 |   8    | arr[4] = 8  |       8-1         |   7   |     1     |       False       | -1   |  -   |
| 5 |   8    | arr[5] = 2  |       2-1         |   1   |    -3     |       True        | --   |  2   |
| 6 |   8    | arr[6] = -3 |       3-1         |   2   |    -2     |       True        | --   |  3   |
| 7 |   8    | arr[7] = -1 |       1-1         |   0   |     4     |       False       | -4   |  -   |
+---+--------+-------------+-------------------+-------+-----------+-------------------+------+------+

+---+--------+-------------+-------------------+-------+-----------+-----------------------------+------+------+
| i | Length | arr[i]      | Math.Abs(arr[i])-1 | index | arr[index]| if (arr[index]<0)          | else | num  |
+---+--------+-------------+-------------------+-------+-----------+-----------------------------+------+------+
| 0 |   8    | arr[0] = 4  |       4-1         |   3   |     7     | arr[3] = 7; 7 < 0 = False   | -7   |  -   |
| 1 |   8    | arr[1] = 3  |       3-1         |   2   |     2     | arr[2] = 2; 2 < 0 = False   | -2   |  -   |
| 2 |   8    | arr[2] = -2 |       2-1         |   1   |     3     | arr[1] = 3; 3 < 0 = False   | -3   |  -   |
| 3 |   8    | arr[3] = -7 |       7-1         |   6   |     3     | arr[6] = 3; 3 < 0 = False   | -3   |  -   |
| 4 |   8    | arr[4] = 8  |       8-1         |   7   |     1     | arr[7] = 1; 1 < 0 = False   | -1   |  -   |
| 5 |   8    | arr[5] = 2  |       2-1         |   1   |    -3     | arr[1] = -3; -3 < 0 = True  | --   |  2   |
| 6 |   8    | arr[6] = -3 |       3-1         |   2   |    -2     | arr[2] = -2; -2 < 0 = True  | --   |  3   |
| 7 |   8    | arr[7] = -1 |       1-1         |   0   |     4     | arr[0] = 4; 4 < 0 = False   | -4   |  -   |
+---+--------+-------------+-------------------+-------+-----------+-----------------------------+------+------+

Final Duplicates: [2, 3]
 

- arr[i] = Current element.
- Math.Abs(arr[i])-1 = Calculated index.
- index = Position we check.
- if = Already visited (duplicate).
- else = First visit, mark negative.
- num = Duplicate added to result.

*/


