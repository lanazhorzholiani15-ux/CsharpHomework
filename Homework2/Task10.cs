using System;
using System.Collections.Generic;


namespace Homework2;

public static class Task10
{
    public static void Run()
    {

        List<string> studentNames = new List<string>();
        List<int> studentGrades = new List<int>();

        
        int option = 0;

        while (option != 5)
        {
            Console.WriteLine("1. add a student");
            Console.WriteLine("2. view studnet list");
            Console.WriteLine("3. view grades");
            Console.WriteLine("4. average grade");
            Console.WriteLine("5. exit");
            Console.Write("choose option(1-5): ");
            try
            {
                option = int.Parse(Console.ReadLine());
                if (option == 1)
                {
                    Console.Write("enter name: ");
                    string name = Console.ReadLine();
                    Console.Write("enter grade(0-100): ");
                    int grade = int.Parse(Console.ReadLine());
                    if (grade < 0 || grade > 100)
                    {
                        throw new ArgumentException("grade must be in range (0-100)");
                    }
                    studentNames.Add(name);
                    studentGrades.Add(grade);
                    Console.WriteLine("student added to the list!");
                }
                else if (option == 2)
                {
                    if (studentNames.Count == 0)
                    {
                        Console.WriteLine("students list are empty!");
                    }
                    else
                    {
                        foreach (string student in studentNames)
                        {
                            Console.Write($" {student}  ");
                        }
                        Console.WriteLine();
                    }
                }
                else if (option == 3)
                {
                    if (studentGrades.Count == 0)
                    {
                        Console.WriteLine("students grades list are empty!");
                    }
                    else
                    {
                        for (int i = 0; i < studentNames.Count; i++)
                        {
                            Console.WriteLine($"student name:{studentNames[i]}; student grade:{studentGrades[i]}");
                        }
                    }

                }
                else if (option == 4)
                {
                    if (studentGrades.Count == 0)
                    {
                        Console.WriteLine("students grades list are empty!");
                    }
                    else
                    {
                        double sum = 0;
                        for (int i = 0; i < studentGrades.Count; i++)
                        {
                            sum += studentGrades[i];
                        }
                        double avarage = sum / studentGrades.Count;
                        Console.WriteLine($"avarage grade: {avarage}");
                    }
                }
                else if(option == 5)
                {
                    Console.WriteLine("exit");
                }
                else
                {
                    Console.WriteLine("choose a valid option 1-5");
                }
            }

            catch(Exception ex)
            {
                Console.WriteLine($"error: {ex.Message}");
            }


        }


    }
}