using System;

namespace Homework2;

public static class Task4
{
    public static void Run()
    {
        string correctPass = "admin123";
        Console.Write("enter password: ");
        string password = Console.ReadLine();
        while(password != correctPass)
        {
            Console.Write("enter password: ");
            password = Console.ReadLine();
        }
        Console.WriteLine("Welcome to the system!");

  
    }
}