using System;

namespace Homework2;

public static class Task3
{
    public static void Run()
    {
        string[] students = { "Nika", "Giorgi", "Ana", "Mariami", "Luka" };

        int count = 0;
        foreach(string student in students)
        {
            Console.Write(student + " ");
            count++;
        }
        Console.WriteLine();
        Console.WriteLine($"there are {count} students");

        int key = 1;
        foreach(string student in students)
        {
            Console.WriteLine($"name : {student}, key : {key} ");
            key++;
        }
        Console.WriteLine("stuents name with at least 5 symbols:");
        foreach(string student in students)
        {
            if (student.Length > 4)
                Console.WriteLine(student);
        }
       
      
        
    }
}