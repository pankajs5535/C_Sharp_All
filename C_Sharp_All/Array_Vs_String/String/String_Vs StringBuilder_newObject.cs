using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Sharp_All.Array_Vs_String.String
{
    public class String_Vs_StringBuilder_newObject
    {
        static void Main1(string[] args)
        {
            // Initial string
            string strMyValue = "Hello Visitor";

            // Create new string instances instead of changing the old one
            strMyValue += " How Are";
            strMyValue += " You ??";

            // Display the final string
            Console.WriteLine(strMyValue);

        }

    }
}
