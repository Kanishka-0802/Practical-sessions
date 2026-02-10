using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Static_ClassDemo
{
    static class MathHelper
    {
        public  static int Add(int a,int b)
        {
           
            return a + b;
        }
        public static int Sub(int a, int b)
        {
            return a - b;
        }
        public static int Multiply(int a, int b)
        {
            return a * b;
        }
        public static int Divide(int a, int b)
        {
            if (b != 0)
            {
                return a / b;
            }
            else
            {
                Console.WriteLine("Denominator cannot be zero");
                return 0;
            }
            
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            int add =MathHelper.Add(7, 8);
            int sub=MathHelper.Sub(7, 8);
            int multi=MathHelper.Multiply(7, 8);
            int divide=MathHelper.Divide(24,4);

            Console.WriteLine("Addition :"+add);
            Console.WriteLine("Multiplication :"+multi);
            Console.WriteLine("Subtraction :"+sub);
            Console.WriteLine("Division :"+divide);
            Console.ReadKey();
        }
    }
}
