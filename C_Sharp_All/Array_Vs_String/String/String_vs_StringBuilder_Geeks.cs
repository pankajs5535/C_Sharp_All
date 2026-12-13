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