using System;
using System.Collections.Generic;
using System.Text;

namespace LeetCode.InterView_Special
{
    public class Remove_Duplicates_from_String
    {
        public static void Main(string[] args)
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
 
 
Input: "programmin"

+---+------+----------+------+-------------------+-------+----------------+
| i | s[i] | result   | j    | s[i] == result[j] | found | Action         |
+---+------+----------+------+-------------------+-------+----------------+
| 0 |  p   |   ""     |  0   | Not executed      | False | Add p          |
| 1 |  r   |   p      |  0   | r == p = False    | False | Add r          |
| 2 |  o   |   pr     |  0   | o == p = False    | False | Continue       |
| 2 |  o   |   pr     |  1   | o == r = False    | False | Add o          |
| 3 |  g   |   pro    |  0   | g == p = False    | False | Continue       |
| 3 |  g   |   pro    |  1   | g == r = False    | False | Continue       |
| 3 |  g   |   pro    |  2   | g == o = False    | False | Add g          |
| 4 |  r   |   prog   |  0   | r == p = False    | False | Continue       |
| 4 |  r   |   prog   |  1   | r == r = True     | True  | Duplicate      |
| 5 |  a   |   prog   |  0   | a == p = False    | False | Continue       |
| 5 |  a   |   prog   |  1   | a == r = False    | False | Continue       |
| 5 |  a   |   prog   |  2   | a == o = False    | False | Continue       |
| 5 |  a   |   prog   |  3   | a == g = False    | False | Add a          |
| 6 |  m   |   proga  |  0   | m == p = False    | False | Continue       |
| 6 |  m   |   proga  |  1   | m == r = False    | False | Continue       |
| 6 |  m   |   proga  |  2   | m == o = False    | False | Continue       |
| 6 |  m   |   proga  |  3   | m == g = False    | False | Continue       |
| 6 |  m   |   proga  |  4   | m == a = False    | False | Add m          |
| 7 |  m   |   progam |  0   | m == p = False    | False | Continue       |
| 7 |  m   |   progam |  1   | m == r = False    | False | Continue       |
| 7 |  m   |   progam |  2   | m == o = False    | False | Continue       |
| 7 |  m   |   progam |  3   | m == g = False    | False | Continue       |
| 7 |  m   |   progam |  4   | m == a = False    | False | Continue       |
| 7 |  m   |   progam |  5   | m == m = True     | True  | Duplicate      |
| 8 |  i   |   progam |  0   | i == p = False    | False | Continue       |
| 8 |  i   |   progam |  1   | i == r = False    | False | Continue       |
| 8 |  i   |   progam |  2   | i == o = False    | False | Continue       |
| 8 |  i   |   progam |  3   | i == g = False    | False | Continue       |
| 8 |  i   |   progam |  4   | i == a = False    | False | Continue       |
| 8 |  i   |   progam |  5   | i == m = False    | False | Add i          |
| 9 |  n   |   progami|  0   | n == p = False    | False | Continue       |
| 9 |  n   |   progami|  1   | n == r = False    | False | Continue       |
| 9 |  n   |   progami|  2   | n == o = False    | False | Continue       |
| 9 |  n   |   progami|  3   | n == g = False    | False | Continue       |
| 9 |  n   |   progami|  4   | n == a = False    | False | Continue       |
| 9 |  n   |   progami|  5   | n == m = False    | False | Continue       |
| 9 |  n   |   progami|  6   | n == i = False    | False | Add n          |
+---+------+----------+------+-------------------+-------+----------------+


+---+-----------+------------+-------+----------------------+-------------------+-------+----------+----------------+
| i | s.Length  | bool found | j = 0 | j < result.Length    | s[i] == result[j] | found | result   | action         |
+---+-----------+------------+-------+----------------------+-------------------+-------+----------+----------------+
| 0 |    10     |   False    |   0   | 0 < 0 = False        | Not executed      | False | ""       | Add p          |
| 1 |    10     |   False    |   0   | 0 < 1 = True         | r == p = False    | False | p        | Add r          |
| 2 |    10     |   False    |   0   | 0 < 2 = True         | o == p = False    | False | pr       | Continue       |
| 2 |    10     |   False    |   1   | 1 < 2 = True         | o == r = False    | False | pr       | Add o          |
| 3 |    10     |   False    |   0   | 0 < 3 = True         | g == p = False    | False | pro      | Continue       |
| 3 |    10     |   False    |   1   | 1 < 3 = True         | g == r = False    | False | pro      | Continue       |
| 3 |    10     |   False    |   2   | 2 < 3 = True         | g == o = False    | False | pro      | Add g          |
| 4 |    10     |   False    |   0   | 0 < 4 = True         | r == p = False    | False | prog     | Continue       |
| 4 |    10     |   False    |   1   | 1 < 4 = True         | r == r = True     | True  | prog     | Duplicate      |
| 5 |    10     |   False    |   0   | 0 < 4 = True         | a == p = False    | False | prog     | Continue       |
| 5 |    10     |   False    |   1   | 1 < 4 = True         | a == r = False    | False | prog     | Continue       |
| 5 |    10     |   False    |   2   | 2 < 4 = True         | a == o = False    | False | prog     | Continue       |
| 5 |    10     |   False    |   3   | 3 < 4 = True         | a == g = False    | False | prog     | Add a          |
| 6 |    10     |   False    |   0   | 0 < 5 = True         | m == p = False    | False | proga    | Continue       |
| 6 |    10     |   False    |   1   | 1 < 5 = True         | m == r = False    | False | proga    | Continue       |
| 6 |    10     |   False    |   2   | 2 < 5 = True         | m == o = False    | False | proga    | Continue       |
| 6 |    10     |   False    |   3   | 3 < 5 = True         | m == g = False    | False | proga    | Continue       |
| 6 |    10     |   False    |   4   | 4 < 5 = True         | m == a = False    | False | proga    | Add m          |
| 7 |    10     |   False    |   0   | 0 < 6 = True         | m == p = False    | False | progam   | Continue       |
| 7 |    10     |   False    |   1   | 1 < 6 = True         | m == r = False    | False | progam   | Continue       |
| 7 |    10     |   False    |   2   | 2 < 6 = True         | m == o = False    | False | progam   | Continue       |
| 7 |    10     |   False    |   3   | 3 < 6 = True         | m == g = False    | False | progam   | Continue       |
| 7 |    10     |   False    |   4   | 4 < 6 = True         | m == a = False    | False | progam   | Continue       |
| 7 |    10     |   False    |   5   | 5 < 6 = True         | m == m = True     | True  | progam   | Duplicate      |
| 8 |    10     |   False    |   0   | 0 < 6 = True         | i == p = False    | False | progam   | Continue       |
| 8 |    10     |   False    |   1   | 1 < 6 = True         | i == r = False    | False | progam   | Continue       |
| 8 |    10     |   False    |   2   | 2 < 6 = True         | i == o = False    | False | progam   | Continue       |
| 8 |    10     |   False    |   3   | 3 < 6 = True         | i == g = False    | False | progam   | Continue       |
| 8 |    10     |   False    |   4   | 4 < 6 = True         | i == a = False    | False | progam   | Continue       |
| 8 |    10     |   False    |   5   | 5 < 6 = True         | i == m = False    | False | progam   | Add i          |
| 9 |    10     |   False    |   0   | 0 < 7 = True         | n == p = False    | False | progami  | Continue       |
| 9 |    10     |   False    |   1   | 1 < 7 = True         | n == r = False    | False | progami  | Continue       |
| 9 |    10     |   False    |   2   | 2 < 7 = True         | n == o = False    | False | progami  | Continue       |
| 9 |    10     |   False    |   3   | 3 < 7 = True         | n == g = False    | False | progami  | Continue       |
| 9 |    10     |   False    |   4   | 4 < 7 = True         | n == a = False    | False | progami  | Continue       |
| 9 |    10     |   False    |   5   | 5 < 7 = True         | n == m = False    | False | progami  | Continue       |
| 9 |    10     |   False    |   6   | 6 < 7 = True         | n == i = False    | False | progami  | Add n          |
+---+-----------+------------+-------+----------------------+-------------------+-------+----------+----------------+

String after removing duplicates: progamin

 
1. i selects each character from the original string.
2. result stores only unique characters.
3. j checks whether the current character already exists in result.
4. If s[i] == result[j], found becomes true.
5. break stops the inner loop when a duplicate is found.
6. if (!found) adds the character to result.
7. The original order of unique characters is maintained.
 
*/