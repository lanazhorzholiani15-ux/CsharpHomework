using System;

namespace Homework2;

public static class Task5
{
    public static void Run()
    {
        int secret = 25;
        int guess;
        

        do
        {
            Console.Write("Guess the secret number: ");
            guess = int.Parse(Console.ReadLine()!);
            if (guess > secret)
            {
                Console.WriteLine("Too high!");
            }
            else if (guess < secret)
            {
                Console.WriteLine("Too low!");
            }
      
        } while (guess != secret);

        Console.WriteLine("Correct!");
    }
}