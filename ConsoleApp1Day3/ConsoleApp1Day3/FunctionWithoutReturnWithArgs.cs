using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1Day3
{
    internal class FunctionWithoutReturnWithArgs
    {
        static void Addition(int x ,int y)
        {
            int res = x + y;
            Console.WriteLine("X + Y : "+res);
        }
        static void Main()
        {
            Addition(1, 2);
            int a, b;
            Console.WriteLine("Function Without Return With Args \n");
            Console.WriteLine("Enter the value of a and b : ");
            a = Convert.ToInt32(Console.ReadLine());
            b = Convert.ToInt32(Console.ReadLine());
            Addition(a, b);
            Console.ReadLine();
        }
    }
}
