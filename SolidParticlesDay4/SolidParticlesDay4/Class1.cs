using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidParticlesDay4
{
    interface inter1
    {
        void Add(int  x, int y);//different login ----- 8
    }
    interface inter2 {
        void Add(int x, int y);//different --------- The sum is 8
    }

    internal class Class1:inter1,inter2
    {
        // explicit interface declaration
        void inter1.Add(int x, int y)
        {
            Console.WriteLine(x+y);
        }
        void inter2.Add(int x, int y)
        {
            Console.WriteLine( "The Sum is : "+(x + y));
        }

        static void Main(string[] args)
        {

            inter1 ob = new Class1();
            ob.Add(4, 4);
            inter2 ob2 = new Class1();
            ob2.Add(1, 4);
            Console.ReadLine();
        }

    }
}
