using System;
using System.Collections.Generic;
using System.Text;

namespace Homework1
{
    internal class StudentScore
    {
        public static void Run()
        {
            Console.Write("Enter Score: ");
            int score = int.Parse(Console.ReadLine());
            if (score > 100 || score < 0)
            {
                Console.WriteLine("Invalid Score");
            }
            else if (score >= 90)
            {
                Console.WriteLine("Grade: A");
            }
            else if (score >= 80)
            {
                Console.WriteLine("Grade: B");
            }
            else if (score >= 70)
            {
                Console.WriteLine("Grade: C");
            }
            else if (score >= 60)
            {
                Console.WriteLine("Grade: D");
            }
            else if(score >= 50)
            {
                Console.WriteLine("Grade: E");
            }
            else
            {
                Console.WriteLine("Grade: F");
            }
        }
    }
}
