using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1Day3
{
    internal class Static_NonStatic
    {
        static int x;
        int y;
        static void Main(string[] args)
        {
            x = 900;
            Static_NonStatic staticnonstatic = new Static_NonStatic();
            staticnonstatic.y = 90;
            Console.WriteLine("Static function Accessing without Objects " + x);
            Console.WriteLine("Non Static function Accessing with Objects " + staticnonstatic.y);
            StaticFunction();
            staticnonstatic.NonStaticFunction();

            Console.ReadLine();


        }
        static void StaticFunction()
        {

            Console.WriteLine("Static Function");   
        }
        void NonStaticFunction()
        {

            Console.WriteLine("Non static Function");
        }
    }
}
