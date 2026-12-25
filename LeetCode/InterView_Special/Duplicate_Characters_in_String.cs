using Microsoft.VisualBasic;
using System;
using static System.Net.Mime.MediaTypeNames;

namespace LeetCode.InterView_Special
{
    public class Duplicate_Characters_in_String
    {
        public static void Main1(string[] args)
        {
            Console.WriteLine("========== Duplicate Characters in String ==========");

            string s = "geeksforgeeks";

            // Convert string to char array
            char[] arr = s.ToCharArray();

            // Sorting without predefined function
            for (int i = 0; i < arr.Length - 1; i++)
            {
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[i] > arr[j])
                    {
                        char temp = arr[i];
                        arr[i] = arr[j];
                        arr[j] = temp;
                    }
                }
            }

            // Find duplicate characters
            for (int i = 0; i < arr.Length;)
            {
                int count = 1;
                // "While the next index is inside the array AND the next character is equal to the current character, keep counting."

                //Part A: Check array boundary i + count < arr.Length

                // Part B: Compare characters arr[i] == arr[i + count]

                // 1 BOUNDARY – Is the next index valid ?

                // 2 COMPARE – Are both characters equal?

                // 3 COUNT – If equal, increase count.

                // while (0 + 1 < 13 && arr[0] == arr[1])

                while (i + count < arr.Length && arr[i] == arr[i + count]) 
                {
                    count++;
                }

              
                if (count > 1)
                {
                    Console.WriteLine(arr[i] + " = " + count);
                }

                i += count;
            }
        }
    }
}

//https://www.geeksforgeeks.org/dsa/print-all-the-duplicates-in-the-input-string/


/*

1. First, understand our array
Original string:
string s = "geeksforgeeks";


After sorting:
Index:  0  1  2  3  4  5  6  7  8  9  10 11 12
Value:  e  e  e  e  f  g  g  k  k  o  r  s  s


Our objective is to count consecutive identical characters.
2. Outer for loop
for (int i = 0; i < arr.Length;)


A for loop normally has three parts:
for (initialization; condition; increment)


In our code:
- int i = 0 → Start from index 0.
- i < arr.Length → Continue while i is less than array length.
- Third part is empty → We manually update i inside the loop.
Why no i++?

Because we don't always want to move one position. Sometimes we need to skip multiple characters that we have already counted.
3. Initialize count
int count = 1;


Why initialize with 1?

Because the current character itself is already counted once.

For example:
e  e  e  e
↑
i = 0


We already have one e, so count = 1.
4. Understand the while loop
Original code:
while (i + count < arr.Length && arr[i] == arr[i + count])
{
    count++;
}


This loop checks whether the next character is identical to the current character.

Let's divide the condition into two parts.

First condition:
i + count < arr.Length


Checks whether the next index is within the array boundary.

Second condition:
arr[i] == arr[i + count]


Checks whether both characters are equal.

&& means both conditions must be true.
Dry run with actual values
Initially:
i = 0;
count = 1;
arr.Length = 13;


Now let's substitute these values into the actual condition.
Iteration 1
while (0 + 1 < 13 && arr[0] == arr[1])


- 1 < 13 → True
- arr[0] == arr[1] → e == e → True
- Both conditions are true.
Therefore:
count++; // count = 2


Iteration 2
while (0 + 2 < 13 && arr[0] == arr[2])


- 2 < 13 → True
- arr[0] == arr[2] → e == e → True
Therefore:
count++; // count = 3


Iteration 3
while (0 + 3 < 13 && arr[0] == arr[3])


- 3 < 13 → True
- arr[0] == arr[3] → e == e → True
Therefore:
count++; // count = 4


Iteration 4
while (0 + 4 < 13 && arr[0] == arr[4])


- 4 < 13 → True
- arr[0] == arr[4] → e == f → False
While loop stops
Final values:
i = 0;
count = 4;



Important: i does not change inside the while loop. Only count changes.
5. Print duplicate characters
if (count > 1)
{
    Console.WriteLine(arr[i] + " = " + count);
}


Why count > 1?

Because we only want duplicate characters.
- e occurs 4 times → Print e = 4.
- f occurs once → Don't print.
6. Update the index
i += count;


This is equivalent to:
i = i + count;


Our current values:
i = 0;
count = 4;


Calculation:
i = 0 + 4
i = 4


Now the next iteration starts at index 4 (f).

Why skip indexes 0, 1, 2 and 3? Because we have already counted all four e characters.
7. Complete dry run
Character group	Starting index (i)	Count	Next index (i)
e e e e	0	4	4
f	4	1	5
g g	5	2	7
k k	7	2	9
o	9	1	10
r	10	1	11
s s	11	2	13
When i = 13, the condition i < arr.Length becomes false, and the loop terminates.

Final output:
e = 4
g = 2
k = 2
s = 2


8. Check your understanding
Suppose the sorted array is:
a  a  a  b  b  c


Initially:
int i = 0;
int count = 1; 



*/