using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number");
            int number = Convert.ToInt32(Console.ReadLine());
            if (number < 10)
            {
                Console.WriteLine("your number is to small");

            }
            else
            {
                if (number > 20)
                {
                    Console.WriteLine("your number is to big");
                }
            }
        }
    }
}
