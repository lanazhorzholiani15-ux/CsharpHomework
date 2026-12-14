using System;
using System.Collections.Generic;
using System.Text;

namespace Homework1
{
    internal class SalesSystem
    {
        public static void Run()
        {
            Console.Write("Product Price: ");
            int price = int.Parse(Console.ReadLine());

            Console.Write("Is VIP: ");
            bool vip = bool.Parse(Console.ReadLine());
            double finPrice;
            int discount;
            if (vip)
            {
                discount = 20;
            }
            else if(!vip && price > 100)
            {
                discount = 10;
            }
            else
            {
                discount = 0;
            }
            finPrice = price - (price * discount / 100);
            Console.WriteLine($"Discount: {discount}%");
            Console.WriteLine($"Final PRice: {finPrice} GEL");
        }
    }
}
