using System;
using System.Collections.Generic;
using System.Text;
using System.Timers;
using System.Xml.Linq;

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
 
+---+--------+--------+-------------------+-------+-----------+-------------------+------+-----+
| i | Length | arr[i] | Math.Abs(arr[i])-1 | index | arr[index]| if (arr[index]<0) | else | num |
+---+--------+--------+-------------------+-------+-----------+-------------------+------+-----+
| 0 |   8    |   4    |       4-1         |   3   |     7     |       False       | -7   |  -  |
| 1 |   8    |   3    |       3-1         |   2   |     2     |       False       | -2   |  -  |
| 2 |   8    |  -2    |       2-1         |   1   |     3     |       False       | -3   |  -  |
| 3 |   8    |  -7    |       7-1         |   6   |     3     |       False       | -3   |  -  |
| 4 |   8    |   8    |       8-1         |   7   |     1     |       False       | -1   |  -  |
| 5 |   8    |   2    |       2-1         |   1   |    -3     |       True        | --   |  2  |
| 6 |   8    |  -3    |       3-1         |   2   |    -2     |       True        | --   |  3  |
| 7 |   8    |  -1    |       1-1         |   0   |     4     |       False       | -4   |  -  |
+---+--------+--------+-------------------+-------+-----------+-------------------+------+-----+

Final Duplicates: [2, 3]
 

- arr[i] = Current element.
- Math.Abs(arr[i])-1 = Calculated index.
- index = Position we check.
- if = Already visited (duplicate).
- else = First visit, mark negative.
- num = Duplicate added to result.

*/


