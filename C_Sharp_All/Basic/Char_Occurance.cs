using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Sharp_All.Basic
{
    class Char_Occurance
    {
        static void Main1(string[] args)
        {

            Console.WriteLine("========== Character Occurrence ==========");

            Console.WriteLine("Enter a string:");
            string str = Console.ReadLine();


            for (int i = 0; i < str.Length; i++)
            {
                int count = 0;
                bool alreadyChecked = false;

                // Check if character already counted
                for (int j = 0; j < i; j++)
                {
                    if (str[j] == str[i]) // check with all duplicate one
                    {
                        alreadyChecked = true;
                        break;
                    }
                }
                // If already counted, skip this character
                if (alreadyChecked)
                    continue;

                // Count occurrences of current character in whole string
                for (int k = 0; k < str.Length; k++)
                {
                    if (str[i] == str[k]) // compare with every character
                    {
                        count++;
                    }
                }

                Console.WriteLine("Occurrence of " + str[i] + " : " + count);
            }

            Console.ReadLine();
        }
    }
}


/*
  

 
+----------+----------------------------------------------+
| Loop     | Purpose                                      |
+----------+----------------------------------------------+
| i        | Picks the current character from the string. |
| j        | Checks whether the character was counted     |
|          | earlier (duplicate check).                   |
| k        | Counts how many times the character occurs   |
|          | in the entire string.                        |
+----------+----------------------------------------------+

j loop  → Checks duplicates and skips already-counted characters.

k loop  → Counts occurrences of the current character.
 

 


 
Sample Input:
programming

Expected Output:
Occurrence of p : 1
Occurrence of r : 2
Occurrence of o : 1
Occurrence of g : 2
Occurrence of a : 1
Occurrence of m : 2
Occurrence of i : 1
Occurrence of n : 1

j LOOP — DUPLICATE CHECKING

+---+---+--------+--------+----------------------+----------------+----------------------+
| i | j | str[i] | str[j] | str[j] == str[i]     | alreadyChecked | Action               |
+---+---+--------+--------+----------------------+----------------+----------------------+
| 0 | - | p      | -      | -                    | false          | No previous character|
| 1 | 0 | r      | p      | false                | false          | Continue             |
| 2 | 0 | o      | p      | false                | false          | Continue             |
| 2 | 1 | o      | r      | false                | false          | Finish j loop        |
| 3 | 0 | g      | p      | false                | false          | Continue             |
| 3 | 1 | g      | r      | false                | false          | Continue             |
| 3 | 2 | g      | o      | false                | false          | Finish j loop        |
| 4 | 0 | r      | p      | false                | false          | Continue             |
| 4 | 1 | r      | r      | true                 | true           | break, then continue |
| 5 | 0 | a      | p      | false                | false          | Continue             |
| 5 | 1 | a      | r      | false                | false          | Continue             |
| 5 | 2 | a      | o      | false                | false          | Continue             |
| 5 | 3 | a      | g      | false                | false          | Continue             |
| 5 | 4 | a      | r      | false                | false          | Finish j loop        |
| 6 | 0 | m      | p      | false                | false          | Continue             |
| 6 | 1 | m      | r      | false                | false          | Continue             |
| 6 | 2 | m      | o      | false                | false          | Continue             |
| 6 | 3 | m      | g      | false                | false          | Continue             |
| 6 | 4 | m      | r      | false                | false          | Continue             |
| 6 | 5 | m      | a      | false                | false          | Finish j loop        |
| 7 | 0 | m      | p      | false                | false          | Continue             |
| 7 | 1 | m      | r      | false                | false          | Continue             |
| 7 | 2 | m      | o      | false                | false          | Continue             |
| 7 | 3 | m      | g      | false                | false          | Continue             |
| 7 | 4 | m      | r      | false                | false          | Continue             |
| 7 | 5 | m      | a      | false                | false          | Continue             |
| 7 | 6 | m      | m      | true                 | true           | break, then continue |
| 8 | 0 | i      | p      | false                | false          | Continue             |
| 8 | 1 | i      | r      | false                | false          | Continue             |
| 8 | 2 | i      | o      | false                | false          | Continue             |
| 8 | 3 | i      | g      | false                | false          | Continue             |
| 8 | 4 | i      | r      | false                | false          | Continue             |
| 8 | 5 | i      | a      | false                | false          | Continue             |
| 8 | 6 | i      | m      | false                | false          | Continue             |
| 8 | 7 | i      | m      | false                | false                | Finish j loop        |
| 9 | 0 | n      | p      | false                | false          | Continue             |
| 9 | 1 | n      | r      | false                | false          | Continue             |
| 9 | 2 | n      | o      | false                | false          | Continue             |
| 9 | 3 | n      | g      | false                | false          | Continue             |
| 9 | 4 | n      | r      | false                | false          | Continue             |
| 9 | 5 | n      | a      | false                | false          | Continue             |
| 9 | 6 | n      | m      | false                | false          | Continue             |
| 9 | 7 | n      | m      | false                | false          | Continue             |
| 9 | 8 | n      | i      | false                | false          | Finish j loop        |
+---+---+--------+--------+----------------------+----------------+----------------------+

k LOOP — OCCURRENCE COUNTING

+---+---+--------+--------+----------------------+-------+
| i | k | str[i] | str[k] | str[i] == str[k]     | count |
+---+---+--------+--------+----------------------+-------+
| 0 | 0 | p      | p      | true                 | 1     |
| 0 | 1 | p      | r      | false                | 1     |
| 0 | 2 | p      | o      | false                | 1     |
| 0 | 3 | p      | g      | false                | 1     |
| 0 | 4 | p      | r      | false                | 1     |
| 0 | 5 | p      | a      | false                | 1     |
| 0 | 6 | p      | m      | false                | 1     |
| 0 | 7 | p      | m      | false                | 1     |
| 0 | 8 | p      | i      | false                | 1     |
| 0 | 9 | p      | n      | false                | 1     |
+---+---+--------+--------+----------------------+-------+
| 1 | 0 | r      | p      | false                | 0     |
| 1 | 1 | r      | r      | true                 | 1     |
| 1 | 2 | r      | o      | false                | 1     |
| 1 | 3 | r      | g      | false                | 1     |
| 1 | 4 | r      | r      | true                 | 2     |
| 1 | 5 | r      | a      | false                | 2     |
| 1 | 6 | r      | m      | false                | 2     |
| 1 | 7 | r      | m      | false                | 2     |
| 1 | 8 | r      | i      | false                | 2     |
| 1 | 9 | r      | n      | false                | 2     |
+---+---+--------+--------+----------------------+-------+
| 2 | 0 | o      | p      | false                | 0     |
| 2 | 1 | o      | r      | false                | 0     |
| 2 | 2 | o      | o      | true                 | 1     |
| 2 | 3 | o      | g      | false                | 1     |
| 2 | 4 | o      | r      | false                | 1     |
| 2 | 5 | o      | a      | false                | 1     |
| 2 | 6 | o      | m      | false                | 1     |
| 2 | 7 | o      | m      | false                | 1     |
| 2 | 8 | o      | i      | false                | 1     |
| 2 | 9 | o      | n      | false                | 1     |
+---+---+--------+--------+----------------------+-------+
| 3 | 0 | g      | p      | false                | 0     |
| 3 | 1 | g      | r      | false                | 0     |
| 3 | 2 | g      | o      | false                | 0     |
| 3 | 3 | g      | g      | true                 | 1     |
| 3 | 4 | g      | r      | false                | 1     |
| 3 | 5 | g      | a      | false                | 1     |
| 3 | 6 | g      | m      | false                | 1     |
| 3 | 7 | g      | m      | false                | 1     |
| 3 | 8 | g      | i      | false                | 1     |
| 3 | 9 | g      | n      | false                | 1     |
+---+---+--------+--------+----------------------+-------+
| 5 | 0 | a      | p      | false                | 0     |
| 5 | 1 | a      | r      | false                | 0     |
| 5 | 2 | a      | o      | false                | 0     |
| 5 | 3 | a      | g      | false                | 0     |
| 5 | 4 | a      | r      | false                | 0     |
| 5 | 5 | a      | a      | true                 | 1     |
| 5 | 6 | a      | m      | false                | 1     |
| 5 | 7 | a      | m      | false                | 1     |
| 5 | 8 | a      | i      | false                | 1     |
| 5 | 9 | a      | n      | false                | 1     |
+---+---+--------+--------+----------------------+-------+
| 6 | 0 | m      | p      | false                | 0     |
| 6 | 1 | m      | r      | false                | 0     |
| 6 | 2 | m      | o      | false                | 0     |
| 6 | 3 | m      | g      | false                | 0     |
| 6 | 4 | m      | r      | false                | 0     |
| 6 | 5 | m      | a      | false                | 0     |
| 6 | 6 | m      | m      | true                 | 1     |
| 6 | 7 | m      | m      | true                 | 2     |
| 6 | 8 | m      | i      | false                | 2     |
| 6 | 9 | m      | n      | false                | 2     |
+---+---+--------+--------+----------------------+-------+
| 8 | 0 | i      | p      | false                | 0     |
| 8 | 1 | i      | r      | false                | 0     |
| 8 | 2 | i      | o      | false                | 0     |
| 8 | 3 | i      | g      | false                | 0     |
| 8 | 4 | i      | r      | false                | 0     |
| 8 | 5 | i      | a      | false                | 0     |
| 8 | 6 | i      | m      | false                | 0     |
| 8 | 7 | i      | m      | false                | 0     |
| 8 | 8 | i      | i      | true                 | 1     |
| 8 | 9 | i      | n      | false                | 1     |
+---+---+--------+--------+----------------------+-------+
| 9 | 0 | n      | p      | false                | 0     |
| 9 | 1 | n      | r      | false                | 0     |
| 9 | 2 | n      | o      | false                | 0     |
| 9 | 3 | n      | g      | false                | 0     |
| 9 | 4 | n      | r      | false                | 0     |
| 9 | 5 | n      | a      | false                | 0     |
| 9 | 6 | n      | m      | false                | 0     |
| 9 | 7 | n      | m      | false                | 0     |
| 9 | 8 | n      | i      | false                | 0     |
| 9 | 9 | n      | n      | true                 | 1     |
+---+---+--------+--------+----------------------+-------+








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