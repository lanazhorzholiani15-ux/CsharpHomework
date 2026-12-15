using System;
using System.Collections.Generic;
using System.Text;

namespace Homework1
{
    internal class TicketSystem
    {
        public static void Run()
        {
            double startPrice = 20;
            Console.Write("Enter age: ");
            int age = int.Parse(Console.ReadLine());
            if (age < 0)
            {
                Console.WriteLine("Invalid age");
                return;
            }

            Console.Write("Are you a student? ");
            bool isStudent = bool.Parse(Console.ReadLine());

            double discount = 0;
            if (age <= 6)
            {
                discount = 100;
            }
            else if (age >= 7 && age <= 17)
            {
                discount = 50;
            }
            else if (age >= 18 && isStudent)
            {
                discount = 20;
            }
            double finalPrice = startPrice * (1 - discount / 100.0);

            Console.WriteLine($"Ticket price: {startPrice} GEL");
            Console.WriteLine($"Discount: {discount}%");
            Console.WriteLine($"Final price: {finalPrice} GEL");

        }
    }
}
