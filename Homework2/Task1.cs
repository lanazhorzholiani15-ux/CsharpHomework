using System;

namespace Homework2;

public static class Task1
{
    public static void Run()
    {
        //1-10 print
        for(int i = 1; i <= 10; i++)
        {
            Console.Write(i + " ");
            
        }
        Console.WriteLine();
        Console.WriteLine("Even");
        //even and oddd
        for(int i = 1; i<= 10; i++)
        {
            if(i % 2 == 0)
            {
                Console.Write(i + " ");
            }
        }
        Console.WriteLine();
        Console.WriteLine("ODD");
        for (int i = 1; i <= 10; i++)
        {
            if (i % 2 != 0)
            {
                Console.Write(i + " ");
            }
        }
        //100 dan 1 mde
        Console.WriteLine();
        Console.WriteLine("-----------------");
        for (int i = 10; i > 0; i--)
        {
            Console.Write(i + " ");
        }
        Console.WriteLine();
    }
}