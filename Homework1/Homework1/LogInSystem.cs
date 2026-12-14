using System;
using System.Collections.Generic;
using System.Text;

namespace Homework1
{
    internal class LogInSystem
    {
        public static void Run()
        {
            string Username = "admin";
            int Password = 12345;
            Console.Write("Username: ");
            string inputName = Console.ReadLine();
            Console.Write("Password: ");
            int inputPass = int.Parse(Console.ReadLine());

            if (Username == inputName && Password == inputPass)
            {
                Console.WriteLine("Login successful!");
            }
            else
            {
                Console.WriteLine("Login Failed!");
            }
        }
    }
}

