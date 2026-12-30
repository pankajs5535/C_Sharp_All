using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace C_Sharp_All.Array_Vs_String.String
{
    public class String_vs_StringBuilder
    {
        static void Main(string[] args)
        {
            string str = "pankaj";
            Stopwatch sw1 = new Stopwatch();
            sw1.Start();
            for (int i = 0; i < 100000; i++)
            {
                str += i;
                //Console.WriteLine(str);

            }
            sw1.Stop();
            //Console.WriteLine(str);


            Console.WriteLine("========== String vs StringBuilder ==========");
            Console.WriteLine("------------------------------------");

            StringBuilder sb = new StringBuilder("Hello");
            Stopwatch sw2 = new Stopwatch();
            sw2.Start();
            for (int i = 0; i < 100000; i++)
            {
                sb.Append(i);
            }
            sw2.Stop();

            Console.WriteLine("Time Taken By String: " + sw1.ElapsedMilliseconds);
            Console.WriteLine("Time Taken By StringBuilder: " + sw2.ElapsedMilliseconds);



            Console.ReadLine();
        }
    }
}


/*
STRING VS STRINGBUILDER

STRING LOOP

+------------+-------+-------------------------------+
| Iteration  | i     | Operation                     |
+------------+-------+-------------------------------+
| Initial    | -     | str = "pankaj"                |
| 1          | 0     | str = "pankaj0"               |
| 2          | 1     | Creates new string "pankaj01" |
| 3          | 2     | Creates new string "pankaj012"|
| 4          | 3     | Creates new string "...0123"  |
| ...        | ...   | New string created each time  |
| 100000     | 99999 | Creates another new string    |
+------------+-------+-------------------------------+

STRINGBUILDER LOOP

+------------+-------+-------------------------------+
| Iteration  | i     | Operation                     |
+------------+-------+-------------------------------+
| Initial    | -     | sb = "Hello"                  |
| 1          | 0     | sb = "Hello0"                 |
| 2          | 1     | sb = "Hello01"                |
| 3          | 2     | sb = "Hello012"               |
| 4          | 3     | sb = "Hello0123"              |
| ...        | ...   | Appends to existing object    |
| 100000     | 99999 | Appends 99999                 |
+------------+-------+-------------------------------+

STRING VS STRINGBUILDER

+------------------+-----------------------------+
| String           | StringBuilder               |
+------------------+-----------------------------+
| Immutable        | Mutable                     |
| Cannot modify    | Can modify existing object |
| Creates new      | Modifies existing buffer   |
| object on change |                             |
| Slower for many  | Faster for many             |
| modifications    | modifications               |
+------------------+-----------------------------+
*/