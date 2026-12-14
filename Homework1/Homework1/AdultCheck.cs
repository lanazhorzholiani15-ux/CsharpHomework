using System;
using System.Collections.Generic;
using System.Text;

namespace Homework1
{
    internal class AdultCheck
    {
        public static void Run() {
            Console.Write("Enter your age: ");
            int age = int.Parse(Console.ReadLine());
            if(age >= 18)
            {
                Console.WriteLine("You are an adult");
            }
            else
            {
                Console.WriteLine("You are a minior");
            }
        }

    }
}
