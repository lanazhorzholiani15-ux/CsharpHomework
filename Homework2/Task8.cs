using System;

namespace Homework2;

public static class Task8
{
    public static void Run()
    {
        Console.Write("Column: ");
        int col = int.Parse(Console.ReadLine());

        for(int i = 0; i < col; i++)
        {
            for(int j = 0; j <= i; j++)
            {
                Console.Write("*" + " ");

            }
            Console.WriteLine();
        }


    }
}