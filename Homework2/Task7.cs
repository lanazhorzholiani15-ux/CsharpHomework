using System;

namespace Homework2;

public static class Task7
{
    public static void Run()
    {
        int[] numbers = { 10, 25, 30, 45, 50, 65, 70 };

        //sum 
        int sum = 0;
        foreach(int number in numbers)
        {
            sum += number;
        }
        Console.WriteLine($"sum of the numbers in array : {sum}");
        //max and min 
        int max = numbers[0];
        int min = numbers[0];
        foreach (int number in numbers)
        {
            if (number > max)
            {
                max = number;
            }
            if(number < min)
            {
                min = number;
            }
        }
        Console.WriteLine($"greatest number is : {max}");
        Console.WriteLine($"smallest number is : {min}");

        //count even numbers
        int CountEven = 0;
        foreach(int number in numbers)
        {
            if(number % 2 == 0)
            {
                CountEven++;
            }
        }
        Console.WriteLine($"even numbers count: {CountEven}");


    }
}