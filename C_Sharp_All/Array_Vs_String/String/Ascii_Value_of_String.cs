using System;

namespace C_Sharp_All.Array_Vs_String.String
{
    public class Ascii_Value_of_String
    {
        static void Main1(string[] args)
        {

            Console.WriteLine("========== ASCII Values of String ==========");


            Console.WriteLine("Ascii_Value_of_String :");

            Console.WriteLine("Enter the string :");
            string str = Console.ReadLine();

            for (int i = 0; i < str.Length; i++)
            {
                bool alreadyChecked = false;

                // check duplicate
                for (int j = 0; j < i; j++)
                {
                    if (str[j] == str[i])
                    {
                        alreadyChecked = true;
                        break;
                    }
                }

                if (alreadyChecked)
                    continue;

                int asciiValue = str[i];

                Console.WriteLine(str[i] + " " + asciiValue);
            }
        }
    }
}



/*

str = "banana"


+---+---+------+--------+----------------------+---------------+-------------+------------+
| i | j | str[i]| str[j]| str[j] == str[i]     | alreadyChecked| Action      | ASCII Value|
+---+---+------+--------+----------------------+---------------+-------------+------------+
| 0 | - |  b   |   -    |         -            | False         | Print b     |     98     |
+---+---+------+--------+----------------------+---------------+-------------+------------+
| 1 | 0 |  a   |   b    |       False          | False         | Print a     |     97     |
+---+---+------+--------+----------------------+---------------+-------------+------------+
| 2 | 0 |  n   |   b    |       False          | False         | Continue    |     -      |
| 2 | 1 |  n   |   a    |       False          | False         | Print n     |    110     |
+---+---+------+--------+----------------------+---------------+-------------+------------+
| 3 | 0 |  a   |   b    |       False          | False         | Continue    |     -      |
| 3 | 1 |  a   |   a    |       True           | True          | break       |     -      |
| 3 | - |  a   |   -    |         -            | True          | continue    |     -      |
+---+---+------+--------+----------------------+---------------+-------------+------------+
| 4 | 0 |  n   |   b    |       False          | False         | Continue    |     -      |
| 4 | 1 |  n   |   a    |       False          | False         | Continue    |     -      |
| 4 | 2 |  n   |   n    |       True           | True          | break       |     -      |
| 4 | - |  n   |   -    |         -            | True          | continue    |     -      |
+---+---+------+--------+----------------------+---------------+-------------+------------+
| 5 | 0 |  a   |   b    |       False          | False         | Continue    |     -      |
| 5 | 1 |  a   |   a    |       True           | True          | break       |     -      |
| 5 | - |  a   |   -    |         -            | True          | continue    |     -      |
+---+---+------+--------+----------------------+---------------+-------------+------------+




class Ascii_Value_of_String
{
   static void Main1(string[] args)
   {
       // Read string input from the user
       Console.WriteLine("Enter a string: ");
       string str = Console.ReadLine();

       Console.WriteLine("===========================================");

       // Printing ASCII values of each character
       foreach (char ch in str)
       {
           int asciiValue = ch;
           Console.WriteLine("Ascii value of " + ch + " is == " + asciiValue);
       }

       // Hold the console window open
       Console.ReadLine();
   }
}


*/
