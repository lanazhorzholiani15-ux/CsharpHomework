using System;

namespace Homework2;

public static class Task2
{
    public static void Run()
    {
        Console.Write("Input: ");
        int num = int.Parse(Console.ReadLine());
        Console.Write("Outpu: ");
        int sum = 0;
        for(int i =0; i <= num; i++)
        {
            sum += i;
        }
        Console.WriteLine(sum);
    }
}