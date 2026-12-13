using System;

namespace C_Sharp_All.Array_Vs_String.String
{
    class Alpha_Numeric_Special_Three
    {
        static void Main1(string[] args)
        {

            Console.WriteLine("========== Alphabet, Numeric and Special Characters - 3 ==========");


            Console.WriteLine("Alpha_Numeric_Special");

            Console.WriteLine("Enter a string:");
            string str = Console.ReadLine();

            int specialCount = 0;
            int capitalCount = 0;
            int smallCount = 0;
            int numberCount = 0;

            for (int i = 0; i < str.Length; i++)
            {
                char ch = str[i];

                // Check for capital letters
                if (ch >= 'A' && ch <= 'Z')
                {
                    capitalCount++;
                }
                // Check for numbers
                else if (ch >= '0' && ch <= '9')
                {
                    numberCount++;
                }
                // Check for small letters
                else if (ch >= 'a' && ch <= 'z')
                {
                    smallCount++;
                }
                // Everything else is special character
                else
                {
                    specialCount++;
                }
            }

            if (specialCount == 0)
                Console.WriteLine("Special Character is Missing");
            else
                Console.WriteLine("Special Character is Available - Count: " + specialCount);

            if (capitalCount == 0)
                Console.WriteLine("Capital Letter is Missing");
            else
                Console.WriteLine("Capital Letter is Available - Count: " + capitalCount);

            if (capitalCount == 0)
                Console.WriteLine("Small Letter is Missing");
            else
                Console.WriteLine("Small Letter is Available - Count: " + smallCount);

            if (numberCount == 0)
                Console.WriteLine("Number is Missing");
            else
                Console.WriteLine("Number is Available - Count: " + numberCount);

            Console.ReadLine();
        }
    }
}