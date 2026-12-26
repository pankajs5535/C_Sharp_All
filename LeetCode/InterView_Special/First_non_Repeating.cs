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
 

+---+------+---+------+--------+---------------+-------+--------+
| i | s[i] | j | s[j] | i != j | s[i] == s[j]  | Found | Result |
+---+------+---+------+--------+---------------+-------+--------+
| 0 |  s   | 0 |  s   | False  |     True      | False |   -    |
| 0 |  s   | 1 |  w   | True   |     False     | False |   -    |
| 0 |  s   | 2 |  i   | True   |     False     | False |   -    |
| 0 |  s   | 3 |  s   | True   |     True      | True  |   -    |
+---+------+---+------+--------+---------------+-------+--------+
| 1 |  w   | 0 |  s   | True   |     False     | False |   -    |
| 1 |  w   | 1 |  w   | False  |     True      | False |   -    |
| 1 |  w   | 2 |  i   | True   |     False     | False |   -    |
| 1 |  w   | 3 |  s   | True   |     False     | False |   -    |
| 1 |  w   | 4 |  s   | True   |     False     | False |   w    |
+---+------+---+------+--------+---------------+-------+--------+
 
*/