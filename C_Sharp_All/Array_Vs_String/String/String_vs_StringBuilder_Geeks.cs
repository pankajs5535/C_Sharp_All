using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Sharp_All.Array_Vs_String.String
{
    public class String_vs_StringBuilder_Geeks
    {
        // Concatenates to String
        public static void concat1(System.String s1)
        {
            // taking a string which
            // is to be Concatenate
            System.String st = "forString";

            // using String.Concat method
            // you can also replace it with
            // s1 = s1 + "forString";
            s1 = System.String.Concat(s1, st);
        }

        // Concatenates to StringBuilder
        public static void concat2(System.Text.StringBuilder s2)
        {
            // using Append method
            // of StringBuilder class
            s2.Append("forString");
        }

        static void Main1(string[] args)
        {
            System.String s1 = "String";

            Console.WriteLine("========== String vs StringBuilder - Geeks ==========");

            concat1(s1); // s1 is not changed
            System.Console.WriteLine("Using String Class: " + s1);

            System.Text.StringBuilder s2 =
                new System.Text.StringBuilder("String");

            concat2(s2); // s2 is changed
            System.Console.WriteLine("Using StringBuilder Class: " + s2);
        }
    }
}


/*




SAMPLE INPUT:
s1 = "String"
s2 = "String"

OUTPUT:
Using String Class: String
Using StringBuilder Class: StringforString


STRING — concat1()

+-------+-------------------------------+----------------------+
| Step  | Statement                     | Value                |
+-------+-------------------------------+----------------------+
| 1     | s1 = "String"                 | String               |
| 2     | st = "forString"              | forString            |
| 3     | String.Concat(s1, st)         | StringforString      |
| 4     | s1 = new concatenated string  | StringforString      |
| 5     | Return to Main1()             | Original s1 unchanged|
| 6     | Print s1                      | String               |
+-------+-------------------------------+----------------------+


STRINGBUILDER — concat2()

+-------+-------------------------------+----------------------+
| Step  | Statement                     | Value                |
+-------+-------------------------------+----------------------+
| 1     | s2 = new StringBuilder(...)   | String               |
| 2     | Pass s2 to concat2(s2)        | String               |
| 3     | s2.Append("forString")        | StringforString      |
| 4     | Return to Main1()             | s2 is modified       |
| 5     | Print s2                      | StringforString      |
+-------+-------------------------------+----------------------+


PASSING PARAMETERS

+------------------+--------------------------+
| String           | StringBuilder            |
+------------------+--------------------------+
| Immutable        | Mutable                  |
| New value        | Existing object modified |
| Reference value  | Object reference passed  |
| Original s1      | Original s2              |
| remains unchanged| gets modified            |
+------------------+--------------------------+




*/