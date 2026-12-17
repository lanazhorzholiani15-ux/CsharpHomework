using System;


namespace Homework2;

public static class Task6
{
    public static void Run()
    {
        try
        {
            Console.Write("first number: ");
            int firstNum = int.Parse(Console.ReadLine());
            Console.Write("second number: ");
            int secondNum = int.Parse(Console.ReadLine());
            Console.Write("operator(+,-,/,*): ");
            string oper = Console.ReadLine();
            if(oper != "+" && oper!= "-" && oper != "*" && oper != "/")
            {
                throw new ArgumentException("invalid operator");
            }
            int result;
            if(oper == "+")
            {
                result = firstNum + secondNum;
            }else if(oper == "-"){
                result = firstNum - secondNum;
            }else if(oper == "*")
            {
                result = firstNum * secondNum;
            }
            else
            {
                result = firstNum / secondNum;
            }
            Console.WriteLine($"result: {result}");
        }
        catch (FormatException)
        {
            Console.WriteLine("format exception occured");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("division by zero occured");
        }catch(Exception ex)
        {
            Console.WriteLine($"error : {ex.Message}");
        }





    }
}