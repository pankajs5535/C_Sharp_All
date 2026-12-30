using System;
using System.Collections.Generic;
using System.Text;

namespace LeetCode.InterView_Special
{
    public class Swap_Two_Numbers
    {
        public static void Main1(string[] args)
        {

            Console.WriteLine("========== Swap Two Numbers ==========");

            Console.Write("Enter First Number: ");
            int a = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Second Number: ");
            int b = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("\nBefore Swapping:");
            Console.WriteLine("a = " + a);
            Console.WriteLine("b = " + b);

            // Swapping without third variable
            a = a + b;
            b = a - b;
            a = a - b;

            Console.WriteLine("\nAfter Swapping:");
            Console.WriteLine("a = " + a);
            Console.WriteLine("b = " + b);

        }
    }
}


/*
 
Sample Input:
a = 10
b = 20

Expected Output:

Before Swapping:
a = 10
b = 20

After Swapping:
a = 20
b = 10


DRY RUN TABLE

+-------+----------------+----------------------+-------+-------+
| Step  | Statement      | Calculation          | a     | b     |
+-------+----------------+----------------------+-------+-------+
| Start | Initial values | -                    | 10    | 20    |
| 1     | a = a + b      | 10 + 20              | 30    | 20    |
| 2     | b = a - b      | 30 - 20              | 30    | 10    |
| 3     | a = a - b      | 30 - 10              | 20    | 10    |
+-------+----------------+----------------------+-------+-------+


FINAL OUTPUT

Before Swapping:
a = 10
b = 20

After Swapping:
a = 20
b = 10
*/



 