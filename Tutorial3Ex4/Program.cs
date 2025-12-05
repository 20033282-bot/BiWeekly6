using System;
using System.Collections.Generic;

namespace Tutorial3Ex4
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>() { 10, 20, 30, 40, 50 };

            Console.WriteLine("Numbers in the list:");
            foreach (int n in numbers)
            {
                Console.WriteLine(n);
            }

            Console.ReadLine();
        }
    }
}
