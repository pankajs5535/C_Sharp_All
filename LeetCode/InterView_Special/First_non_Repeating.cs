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

            for (int i = 0; i < n; ++i)
            {
                bool found = false;

                for (int j = 0; j < n; ++j)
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


- i = 1
- s[i] = 'w'
- The inner loop checks all characters.
- No other 'w' is found.
- found remains false.
Then if (!found) executes and stores 'w' in result.

+---+---+------+-------+--------+---------------+-------+--------+
| i | j | s[i] | s[j]  | i != j | s[i] == s[j]  | Found | Result |
+---+---+------+-------+--------+---------------+-------+--------+
| 0 | 0 |  s   |   s   | False  |     True      | False |   -    |
| 0 | 1 |  s   |   w   | True   |     False     | False |   -    |
| 0 | 2 |  s   |   i   | True   |     False     | False |   -    |
| 0 | 3 |  s   |   s   | True   |     True      | True  |   -    |
+---+---+------+-------+--------+---------------+-------+--------+
| 1 | 0 |  w   |   s   | True   |     False     | False |   -    |
| 1 | 1 |  w   |   w   | False  |     True      | False |   -    |
| 1 | 2 |  w   |   i   | True   |     False     | False |   -    |
| 1 | 3 |  w   |   s   | True   |     False     | False |   -    |
| 1 | 4 |  w   |   s   | True   |     False     | False |   w    |
+---+---+------+-------+--------+---------------+-------+--------+
*/