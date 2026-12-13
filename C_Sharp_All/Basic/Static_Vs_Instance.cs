
using System;

namespace C_Sharp_All.Basic
{
    public class Static_Vs_Instance
    {
        // Instance Variables
        public string studentName;
        public int age;

        // Static Variable
        public static string collegeName = "ABC College";

        public void Display()
        {
            Console.WriteLine("Student Name: " + studentName);
            Console.WriteLine("Age: " + age);
            Console.WriteLine("College: " + collegeName);
        }

        public static void Main1(string[] args)
        {

            Console.WriteLine("========== Static vs Instance ==========");

            // Creating first object
            Static_Vs_Instance s1 = new Static_Vs_Instance();
            s1.studentName = "Rahul";
            s1.age = 22;

            // Creating second object
            Static_Vs_Instance s2 = new Static_Vs_Instance();
            s2.studentName = "Amit";
            s2.age = 25;

            // Display first object
            Console.WriteLine("First Student:");
            s1.Display();

            // Display second object
            Console.WriteLine("\nSecond Student:");
            s2.Display();

            // Changing static variable
            Static_Vs_Instance.collegeName = "Pune University";

            Console.WriteLine("\nAfter Changing Static Variable:");

            s1.Display();
            s2.Display();
        }
    }
}
