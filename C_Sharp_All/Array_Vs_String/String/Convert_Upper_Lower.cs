using System;

namespace C_Sharp_All.Array_Vs_String.String
{
    class Convert_Upper_Lower
    {
        static void Main1(string[] args)
        {
            Console.WriteLine("========== Convert Uppercase to Lowercase ==========");
            
            // Read string input from the user
            Console.WriteLine("Enter a string: ");
            string str = Console.ReadLine();

            Console.WriteLine("===========================================");

            // Converting uppercase to lowercase and lowercase to uppercase
            foreach (char ch in str)
            {
                if (ch >= 'A' && ch <= 'Z') // Uppercase letter
                {
                    char lower = (char)(ch + 32); // Convert to lowercase
                    Console.WriteLine(ch + "     " + lower);
                }
                else if (ch >= 'a' && ch <= 'z') // Lowercase letter
                {
                    char upper = (char)(ch - 32); // Convert to uppercase
                    Console.WriteLine(ch + "     " + upper);
                }
                else // Special characters
                {
                    Console.Write(ch); // Just print special characters as they are
                }
            }

            // Hold the console window open
            Console.ReadLine();
        }
    }
}


/*
Sample Input:
Hello World 123!

Expected Output:
H     h
e     E
l     L
l     L
o     O
      (space)
W     w
o     O
r     R
l     L
d     D
      (space)
1     2     3     !

DRY RUN TABLE

+---+------+----------------------+----------------------+-------------------+
| i | ch   | Condition            | Conversion           | Output            |
+---+------+----------------------+----------------------+-------------------+
| 0 | H    | 'A' <= ch <= 'Z'     | H + 32 = h           | H     h           |
| 1 | e    | 'a' <= ch <= 'z'     | e - 32 = E           | e     E           |
| 2 | l    | 'a' <= ch <= 'z'     | l - 32 = L           | l     L           |
| 3 | l    | 'a' <= ch <= 'z'     | l - 32 = L           | l     L           |
| 4 | o    | 'a' <= ch <= 'z'     | o - 32 = O           | o     O           |
| 5 | ' '  | Special character    | No conversion        | Space             |
| 6 | W    | 'A' <= ch <= 'Z'     | W + 32 = w           | W     w           |
| 7 | o    | 'a' <= ch <= 'z'     | o - 32 = O           | o     O           |
| 8 | r    | 'a' <= ch <= 'z'     | r - 32 = R           | r     R           |
| 9 | l    | 'a' <= ch <= 'z'     | l - 32 = L           | l     L           |
|10 | d    | 'a' <= ch <= 'z'     | d - 32 = D           | d     D           |
|11 | ' '  | Special character    | No conversion        | Space             |
|12 | 1    | Special character    | No conversion        | 1                 |
|13 | 2    | Special character    | No conversion        | 2                 |
|14 | 3    | Special character    | No conversion        | 3                 |
|15 | !    | Special character    | No conversion        | !                 |
+---+------+----------------------+----------------------+-------------------+

IMPORTANT LOGIC

+---------------------------+-----------------------------+
| Condition                 | Meaning                     |
+---------------------------+-----------------------------+
| ch >= 'A' && ch <= 'Z'    | Character is uppercase      |
| ch + 32                   | Converts uppercase to lower |
| ch >= 'a' && ch <= 'z'    | Character is lowercase      |
| ch - 32                   | Converts lowercase to upper |
| else                      | Special character or digit  |
+---------------------------+-----------------------------+

ASCII DIFFERENCE:
'A' = 65, 'a' = 97
97 - 65 = 32

Therefore:
Uppercase → Lowercase = ch + 32
Lowercase → Uppercase = ch - 32
*/