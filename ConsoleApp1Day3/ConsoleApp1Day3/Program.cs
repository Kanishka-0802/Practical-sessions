using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1Day3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Addition();
            Console.ReadLine();
        }
        static void Addition()
        {
            Console.WriteLine("Function without Return and without Paramaters :");
            Console.WriteLine("Enter a First Number : ");
            int num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter a second Number :  ");
            int num2 = Convert.ToInt32(Console.ReadLine());
            int sum = num1 + num2;
            Console.WriteLine("The Sum is : " + sum);
          



        }
    }
}
