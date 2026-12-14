using System;
using System.Collections.Generic;
using System.Text;

namespace Homework1
{
    internal class LargestNumber
    {
        public static void Run()
        {
            Console.Write("Enter first numbre :");
            int firstNum = int.Parse(Console.ReadLine());

            Console.Write("Enter second numbre :");
            int secondNum = int.Parse(Console.ReadLine());

            Console.Write("Enter third numbre :");
            int thirdNum = int.Parse(Console.ReadLine());

            Console.Write("Largest Number: ");
            if(firstNum > secondNum && firstNum > thirdNum)
            {
                Console.WriteLine(firstNum);
            }
            else if(secondNum > firstNum && secondNum > thirdNum)
            {
                Console.WriteLine(secondNum);
            }
            else
            {
                Console.WriteLine(thirdNum);
            }

        }
    }
}
