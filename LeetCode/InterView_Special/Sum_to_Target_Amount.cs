using System;
using System.Collections.Generic;
using System.Text;

namespace LeetCode.InterView_Special
{
    public class Sum_to_Target_Amount
    {
        static void Main1(string[] args)
        {

            Console.WriteLine("========== Sum to Target Amount ==========");


            Console.Write("Enter array size: ");
            int size = Convert.ToInt32(Console.ReadLine());

            int[] numbers = new int[size];

            // Take array input from user
            Console.WriteLine("Enter array elements:");

            for (int i = 0; i < size; i++)
            {
                //Console.Write("Element " + (i + 1) + ": ");
                numbers[i] = Convert.ToInt32(Console.ReadLine());
            }

            // Take target amount
            Console.Write("Enter target amount: ");
            int targetAmount = Convert.ToInt32(Console.ReadLine());

            bool found = false;

            // Find two numbers
            for (int i = 0; i < numbers.Length; i++)
            {
                for (int j = i + 1; j < numbers.Length; j++)
                {
                    if (numbers[i] + numbers[j] == targetAmount)
                    {
                        Console.WriteLine("\nNumbers are: " + numbers[i] + " and " + numbers[j]);
                        found = true;
                        break;
                    }
                }
                if (found)
                    break;
            }
            if (!found)
            {
                Console.WriteLine("\nNo matching Pair found.");
            }

        }
    }
}


/*
 
 
+---+---+------------+------------+---------+--------------+-------+----------------+
| i | j | numbers[i] | numbers[j] | Sum     | Sum == target| found | Action         |
+---+---+------------+------------+---------+--------------+-------+----------------+
| 0 | 1 |     2      |     7      |  9      |    False     | False | Continue       |
| 0 | 2 |     2      |    11      |  13     |    False     | False | Continue       |
| 0 | 3 |     2      |    15      |  17     |    False     | False | Continue       |
+---+---+------------+------------+---------+--------------+-------+----------------+
| 1 | 2 |     7      |    11      |  18     |    False     | False | Continue       |
| 1 | 3 |     7      |    15      |  22     |    False     | False | Continue       |
+---+---+------------+------------+---------+--------------+-------+----------------+
| 2 | 3 |    11      |    15      |  26     |    True      | True  | Pair found     |
+---+---+------------+------------+---------+--------------+-------+----------------+

Final Pair: 11 and 15

Numbers are: 11 and 15


 
+-------------------------------+-----------------------------+
| Code                          | Purpose                     |
+-------------------------------+-----------------------------+
| i = 0                         | Select first number         |
| j = i + 1                     | Select next number          |
| numbers[i] + numbers[j]       | Add both numbers            |
| Sum == targetAmount           | Check target condition      |
| found = true                  | Pair found                  |
| break                         | Stop inner loop             |
| if (found) break              | Stop outer loop             |
| if (!found)                   | No matching pair found      |
+-------------------------------+-----------------------------+
 


*/ 