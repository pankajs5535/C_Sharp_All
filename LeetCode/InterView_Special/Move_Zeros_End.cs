using System;
using System.Collections.Generic;
using System.Text;

namespace LeetCode.InterView_Special
{
    public class Move_Zeros_End
    {
        static void PushZerosToEnd(int[] arr)
        {
            int count = 0;

            // Move non-zero elements to front
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] != 0)
                {
                    arr[count] = arr[i];
                    count++;
                }
            }

            // Fill remaining positions with zeros
            while (count < arr.Length)
            {
                arr[count] = 0;
                count++;
            }
        }

        public static void Main1(string[] args)
        {
            Console.WriteLine("========== Move Zeros to End of Array ==========");

            Console.Write("Enter array size: ");
            int size = Convert.ToInt32(Console.ReadLine());

            int[] arr = new int[size];

            Console.WriteLine("Enter array elements:");

            for (int i = 0; i < size; i++)
            {
                arr[i] = Convert.ToInt32(Console.ReadLine());
            }

            // Call method
            PushZerosToEnd(arr);

            Console.WriteLine("Array after moving zeros to end:");

            foreach (int num in arr)
            {
                Console.Write(num + " ");
            }
        }
    }
}


/*
  
 
+---+--------+-------------+----------------+----------------+---------------+
| i | arr[i] | arr[i] != 0 | count (before) | Action         | count (after) |
+---+--------+-------------+----------------+----------------+---------------+
| 0 |   1    |    True     |       0        | arr[0] = 1     |       1       |
| 1 |   0    |    False    |       1        | No action      |       1       |
| 2 |   3    |    True     |       1        | arr[1] = 3     |       2       |
| 3 |   0    |    False    |       2        | No action      |       2       |
| 4 |   5    |    True     |       2        | arr[2] = 5     |       3       |
| 5 |   0    |    False    |       3        | No action      |       3       |
| 6 |   7    |    True     |       3        | arr[3] = 7     |       4       |
+---+--------+-------------+----------------+----------------+---------------+

Array after first loop:
[1, 3, 5, 7, 5, 0, 7]
 

/*
+-------+-----------------------------+-------------+---------------+
| count | count < arr.Length          | Action      | count (after) |
+-------+-----------------------------+-------------+---------------+
|   4   |           True              | arr[4] = 0  |       5       |
|   5   |           True              | arr[5] = 0  |       6       |
|   6   |           True              | arr[6] = 0  |       7       |
|   7   |           False             | Loop stops  |       7       |
+-------+-----------------------------+-------------+---------------+

Final Array:
[1, 3, 5, 7, 0, 0, 0]
*/


*/