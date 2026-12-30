using Microsoft.VisualBasic;
using System;
using static System.Net.Mime.MediaTypeNames;

namespace LeetCode.InterView_Special
{
    public class Duplicate_Characters_in_String
    {
        //public static void Main1(string[] args)
        static void Main1(string[] args)
        {
            Console.WriteLine("========== Duplicate Characters in String ==========");

            string s = "geeksforgeeks";

            // Convert string to char array
            char[] arr = s.ToCharArray();

            // Sorting without predefined function
            for (int i = 0; i < arr.Length - 1; i++)
            {
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[i] > arr[j])
                    {
                        char temp = arr[i];
                        arr[i] = arr[j];
                        arr[j] = temp;
                    }
                }
            }

            // Find duplicate characters
            for (int i = 0; i < arr.Length;)
            {
                int count = 1;
                // "While the next index is inside the array AND the next character is equal to the current character, keep counting."

                //Part A: Check array boundary i + count < arr.Length

                // Part B: Compare characters arr[i] == arr[i + count]

                // 1 BOUNDARY – Is the next index valid ?

                // 2 COMPARE – Are both characters equal?

                // 3 COUNT – If equal, increase count.

                // while (0 + 1 < 13 && arr[0] == arr[1])

                while (i + count < arr.Length && arr[i] == arr[i + count]) 
                {
                    count++;
                }

              
                if (count > 1)
                {
                    Console.WriteLine(arr[i] + " = " + count);
                }

                i += count;
            }
        }
    }
}

//https://www.geeksforgeeks.org/dsa/print-all-the-duplicates-in-the-input-string/


/*

 Original:  g e e k s f o r g e e k s

Sorted:    e e e e e f g g k k o r s
Index:     0 1 2 3 4 5 6 7 8 9 10 11 12



+---+---+--------+--------+-----------------------------+---------+
| i | j | arr[i] | arr[j] | Condition (arr[i] > arr[j]) | Action  |
+---+---+--------+--------+-----------------------------+---------+
| 0 | 1 |   g    |   e    |            True             | Swap    |
| 0 | 2 |   e    |   e    |            False            | No swap |
| 0 | 3 |   e    |   k    |            False            | No swap |
| 0 | 4 |   e    |   s    |            False            | No swap |
+---+---+--------+--------+-----------------------------+---------+
| . | . |   .    |   .    |              .              |   ...   |
+---+---+--------+--------+-----------------------------+---------+

Final Sorted Array:
e  e  e  e  e  f  g  g  k  k  o  r  s


 
 

 +----+--------+-------+---------+--------------+-------------------------------+-------+--------+--------+
| i  | arr[i] | count | i+count | arr[i+count] | while condition               | Compa | Fcount | Output |
+----+--------+-------+---------+--------------+-------------------------------+-------+--------+--------+
| 0  |   e    |   1   |    1    |      e       | 1 < 13 && e == e              | True  |   5    | e = 5  |
| 0  |   e    |   2   |    2    |      e       | 2 < 13 && e == e              | True  |   5    |   -    |
| 0  |   e    |   3   |    3    |      e       | 3 < 13 && e == e              | True  |   5    |   -    |
| 0  |   e    |   4   |    4    |      e       | 4 < 13 && e == e              | True  |   5    |   -    |
| 0  |   e    |   5   |    5    |      f       | 5 < 13 && e == f              | False |   5    |   -    |
+----+--------+-------+---------+--------------+-------------------------------+-------+--------+--------+
| 5  |   f    |   1   |    6    |      g       | 6 < 13 && f == g              | False |   1    |   -    |
+----+--------+-------+---------+--------------+-------------------------------+-------+--------+--------+
| 6  |   g    |   1   |    7    |      g       | 7 < 13 && g == g              | True  |   2    | g = 2  |
| 6  |   g    |   2   |    8    |      k       | 8 < 13 && g == k              | False |   2    |   -    |
+----+--------+-------+---------+--------------+-------------------------------+-------+--------+--------+
| 8  |   k    |   1   |    9    |      k       | 9 < 13 && k == k              | True  |   2    | k = 2  |
| 8  |   k    |   2   |   10    |      o       | 10 < 13 && k == o             | False |   2    |   -    |
+----+--------+-------+---------+--------------+-------------------------------+-------+--------+--------+
| 10 |   o    |   1   |   11    |      r       | 11 < 13 && o == r             | False |   1    |   -    |
+----+--------+-------+---------+--------------+-------------------------------+-------+--------+--------+
| 11 |   r    |   1   |   12    |      s       | 12 < 13 && r == s             | False |   1    |   -    |
+----+--------+-------+---------+--------------+-------------------------------+-------+--------+--------+
| 12 |   s    |   1   |   13    |     N/A      | 13 < 13 (Boundary False)      | False |   1    |   -    |
+----+--------+-------+---------+--------------+-------------------------------+-------+--------+--------+




Final Output:
e = 5
g = 2
k = 2
 

+----------------------+-------------------------------+-------------------------------+
| Feature              | Character Occurrence Program  | Duplicate Character Program   |
+----------------------+-------------------------------+-------------------------------+
| Goal                 | Finds frequency of all        | Finds only repeated           |
|                      | characters                    | characters                    |
+----------------------+-------------------------------+-------------------------------+
| Counting Step        | count += 1                    | count += 1                    |
+----------------------+-------------------------------+-------------------------------+
| Final Filter         | No filter                     | count > 1                     |
+----------------------+-------------------------------+-------------------------------+
| Input                | banana                        | banana                        |
+----------------------+-------------------------------+-------------------------------+
| Output               | b = 1, a = 3, n = 2           | a = 3, n = 2                  |
+----------------------+-------------------------------+-------------------------------+
| Unique String        | cat                           | cat                           |
+----------------------+-------------------------------+-------------------------------+
| Output               | c = 1, a = 1, t = 1           | Nothing / Empty               |
+----------------------+-------------------------------+-------------------------------+
 


 

*/

