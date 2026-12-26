using System;
using System.Collections.Generic;
using System.Text;

namespace LeetCode.InterView_Special
{
    public class Remove_Duplicates_from_String
    {
        public static void Main1(string[] args)
        {

            Console.WriteLine("========== Remove Duplicate Characters from String ==========");


            Console.Write("Enter a string: ");
            string s = Console.ReadLine();

            string result = "";

            for (int i = 0; i < s.Length; i++)
            {
                bool found = false;

                // Check if character already exists in result
                for (int j = 0; j < result.Length; j++)
                {
                    if (s[i] == result[j])
                    {
                        found = true;
                        break;
                    }
                }

                // Add only unique character
                if (!found)
                {
                    result += s[i];
                }
            }

            Console.WriteLine("String after removing duplicates: " + result);
        }
    }
}


/*
 
+---+------+----------+--------+-------------------+-------+----------------+
| i | s[i] | result   | j      | s[i] == result[j] | found | Action         |
+---+------+----------+--------+-------------------+-------+----------------+
| 0 |  p   |   ""     |  -     |        -          | False | Add p          |
| 1 |  r   |   p      |   0    |      False        | False | Add r          |
| 2 |  o   |   pr     |   0    |      False        | False | Continue       |
| 2 |  o   |   pr     |   1    |      False        | False | Add o          |
| 3 |  g   |   pro    |   0    |      False        | False | Continue       |
| 3 |  g   |   pro    |   1    |      False        | False | Continue       |
| 3 |  g   |   pro    |   2    |      False        | False | Add g          |
| 4 |  r   |   prog   |   0    |      False        | False | Continue       |
| 4 |  r   |   prog   |   1    |      True         | True  | Duplicate      |
| 5 |  a   |   prog   |   0    |      False        | False | Continue       |
| 5 |  a   |   prog   |   1    |      False        | False | Continue       |
| 5 |  a   |   prog   |   2    |      False        | False | Continue       |
| 5 |  a   |   prog   |   3    |      False        | False | Add a          |
| 6 |  m   |   proga  |   0    |      False        | False | Continue       |
| 6 |  m   |   proga  |   1    |      False        | False | Continue       |
| 6 |  m   |   proga  |   2    |      False        | False | Continue       |
| 6 |  m   |   proga  |   3    |      False        | False | Continue       |
| 6 |  m   |   proga  |   4    |      False        | False | Add m          |
| 7 |  m   |   progam |   0    |      False        | False | Continue       |
| 7 |  m   |   progam |   1    |      False        | False | Continue       |
| 7 |  m   |   progam |   2    |      False        | False | Continue       |
| 7 |  m   |   progam |   3    |      False        | False | Continue       |
| 7 |  m   |   progam |   4    |      False        | False | Continue       |
| 7 |  m   |   progam |   5    |      True         | True  | Duplicate      |
| 8 |  i   |   progam |   0    |      False        | False | Continue       |
| 8 |  i   |   progam |   1    |      False        | False | Continue       |
| 8 |  i   |   progam |   2    |      False        | False | Continue       |
| 8 |  i   |   progam |   3    |      False        | False | Continue       |
| 8 |  i   |   progam |   4    |      False        | False | Continue       |
| 8 |  i   |   progam |   5    |      False        | False | Continue       |
| 8 |  i   |   progam |   6    |      False        | False | Add i          |
| 9 |  n   |   progami|   0    |      False        | False | Continue       |
| 9 |  n   |   progami|   1    |      False        | False | Continue       |
| 9 |  n   |   progami|   2    |      False        | False | Continue       |
| 9 |  n   |   progami|   3    |      False        | False | Continue       |
| 9 |  n   |   progami|   4    |      False        | False | Continue       |
| 9 |  n   |   progami|   5    |      False        | False | Continue       |
| 9 |  n   |   progami|   6    |      False        | False | Continue       |
| 9 |  n   |   progami|   7    |      False        | False | Add n          |
+---+------+----------+--------+-------------------+-------+----------------+


String after removing duplicates: progamin

 
1. i selects each character from the original string.
2. result stores only unique characters.
3. j checks whether the current character already exists in result.
4. If s[i] == result[j], found becomes true.
5. break stops the inner loop when a duplicate is found.
6. if (!found) adds the character to result.
7. The original order of unique characters is maintained.
 
*/