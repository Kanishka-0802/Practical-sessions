using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1Day3
{
    internal class FunctionWithReturnWithArgs
    {
        static int Addition(int x,int y)
        {
            int res;
            res = x + y;
            return res;
        }
        static  void Main()
        {
            Console.WriteLine("Function with Args with Return Types: ");
            Console.WriteLine("Enter the num for a and b : ");
           int a =Convert.ToInt16( Console.ReadLine());
           int b = Convert.ToInt16(Console.ReadLine());
            int res = Addition(a, b);
            Console.WriteLine("Result : "+res);
            Console.ReadLine();

        }
    }
}
