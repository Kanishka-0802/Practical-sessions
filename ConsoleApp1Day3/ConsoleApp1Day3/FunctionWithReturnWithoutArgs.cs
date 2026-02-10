using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1Day3
{
    internal class FunctionWithReturnWithoutArgs
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Function With Return Without Args \n");
            Console.WriteLine("Addition Result : " + Addition());

            //int result = Addition();
            //Console.WriteLine("Addition Result : " + result);
            
            Console.ReadLine();

        }
        static int Addition()
        {

            Console.WriteLine("Enter a First Number : ");
            int num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter a second Number :  ");
            int num2 = Convert.ToInt32(Console.ReadLine());
            int sum = num1 + num2;
            return sum;
        }
      
    }
}
