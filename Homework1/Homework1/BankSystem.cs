using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Security.AccessControl;
using System.Text;

namespace Homework1
{
    internal class BankSystem
    {
        public static void Run()
        {
            double balance = 1000;
            Console.WriteLine("1. check balance");
            Console.WriteLine("2. Deposit");
            Console.WriteLine("3. Withdraw");


            Console.Write("Choose operation: ");
            int operation = int.Parse(Console.ReadLine());
            if (operation == 1) {
                Console.WriteLine($"balance : {balance} GEL ");
            }
            else if (operation == 2)
            {
                Console.Write("Enter amount: ");
                double amount = double.Parse(Console.ReadLine());
                balance += amount;
                Console.WriteLine($"New Balance: {balance} GEL");
            }
            else if(operation == 3)
            {
                Console.Write("Enter amount: ");
                double amountWitdr = double.Parse(Console.ReadLine());
                if (balance >= amountWitdr)
                {
                    balance -= amountWitdr;
                    Console.WriteLine($"New Balance: {balance} GEL");
                }
                else
                {
                    Console.WriteLine("Insufficient balance");
                }
            }
            else
            {
                Console.WriteLine("Invalid Operation!");
            }

        }
    }
}
