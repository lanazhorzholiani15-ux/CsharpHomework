using System;

namespace Homework2;

public static class Task9
{
    public static void Run()
    {
        Console.Write("entre max number for the multiplication table: ");
        int maxnumber = int.Parse(Console.ReadLine());
        for(int i = 1; i <= maxnumber; i++)
        {
            for(int j = 1; j <= maxnumber; j++)
            {
                 Console.Write((i * j) + "   " );
            }
            Console.WriteLine();

            
        }
        
    }
}