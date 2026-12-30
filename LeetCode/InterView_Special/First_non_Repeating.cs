using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LeetCode.InterView_Special
{
    public class First_non_Repeating
    {
        public static void Main1(string[] args)
        {

            Console.WriteLine("========== First Non-Repeating Character ==========");

            Console.Write("Enter a string: ");
            string s = Console.ReadLine();

            int n = s.Length;
            char result = '$';

            for (int i = 0; i < n; i++)
            {
                bool found = false;

                for (int j = 0; j < n; j++)
                {
                    if (i != j && s[i] == s[j])
                    {
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    result = s[i];
                    break;
                }
            }

            Console.WriteLine("First Non-Repeating Character: " + result);
        }
    }
}

/*
 
Swiss

 
 
Input: "swiss"

+---+---+------+-------+-------------------+---------------------+-------+---------+--------+
| i | j | s[i] | s[j]  | i != j            | s[i] == s[j]        | Found | !found  | Result |
+---+---+------+-------+-------------------+---------------------+-------+---------+--------+
| 0 | 0 |  s   |   s   | 0 != 0 = False    | s == s = True       | False |    -    |   -    |
| 0 | 1 |  s   |   w   | 0 != 1 = True     | s == w = False      | False |    -    |   -    |
| 0 | 2 |  s   |   i   | 0 != 2 = True     | s == i = False      | False |    -    |   -    |
| 0 | 3 |  s   |   s   | 0 != 3 = True     | s == s = True       | True  |    -    |   -    |
+---+---+------+-------+-------------------+---------------------+-------+---------+--------+
| 1 | 0 |  w   |   s   | 1 != 0 = True     | w == s = False      | False |    -    |   -    |
| 1 | 1 |  w   |   w   | 1 != 1 = False    | w == w = True       | False |    -    |   -    |
| 1 | 2 |  w   |   i   | 1 != 2 = True     | w == i = False      | False |    -    |   -    |
| 1 | 3 |  w   |   s   | 1 != 3 = True     | w == s = False      | False |    -    |   -    |
| 1 | 4 |  w   |   s   | 1 != 4 = True     | w == s = False      | False |  True   | **w**  |
+---+---+------+-------+-------------------+---------------------+-------+---------+--------+

Remember the execution flow
1) Take one character using outer loop (i).
2) Assume it is unique (found = false).
3) Compare it with every character using inner loop (j).
4) If another matching character exists → found = true → break inner loop.
5) If !found → store character in result.
6) Break outer loop because the first answer is found.
7) Print result after the loops.
 


*/