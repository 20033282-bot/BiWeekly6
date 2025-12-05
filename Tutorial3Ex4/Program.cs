//THIS IS MY FINAL PRACTISE//
using System;

using System.Collections.Generic;
using Internal;



namespace Tutorial3Ex4
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>() { 5, 15, 25, 35, 45 };


            Console.WriteLine("This is my updated version for practice.");

            foreach (int n in numbers)
            {
                Console.WriteLine(n);
            }

            Console.ReadLine();
        }
    }
}
