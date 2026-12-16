using Homework2;

internal class Program
{
    private static void Main(string[] args)
    {
       
        Console.WriteLine("------TASK1--------");
        Task1.Run();


        Console.WriteLine("------Sum Numbers--------");
        Task2.Run();
        Console.WriteLine("------Studnets Name--------");
        Task3.Run();

        

        Console.WriteLine("------Password System(correct: admin123)--------");
        Task4.Run();
        

        Console.WriteLine("------Guess the secret number(25)--------");
        Task5.Run();
        Console.ReadKey();
        Console.WriteLine("------TASK1--------");


    }
}