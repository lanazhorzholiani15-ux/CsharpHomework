using System;
using System.Collections.Generic;
using System.Text;

namespace Homework1
{
    internal class EvenOdd
    {
        public static void Run() {
            Console.Write("Enter number: ");
            double num = double.Parse(Console.ReadLine());
            if(num % 2 == 0)
            {
                Console.WriteLine("Result : Even");
            }
            else
            {
                Console.WriteLine("Result : Odd");
            }
        }
    }
}
