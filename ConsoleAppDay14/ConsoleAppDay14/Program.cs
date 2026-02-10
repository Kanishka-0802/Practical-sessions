using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppDay14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ClassDemo demo = new ClassDemo();
            //demo.OptionalParameter(20,30);
            //demo.NamedParameter(x:50);

            //demo.delegetemethod();

            //Taskdemo demo = new Taskdemo();
            //demo.NonParellel();
            //demo.Parellel();

            //demo.TaskAwaitdemo();

            Csharp7 obj = new Csharp7();
            //var res = obj.turpledemo();

            //Console.WriteLine("ID : "+res.Item1);
            //Console.WriteLine("ID : "+res.Item2);
            //deconstruction

            //(var id,var name)=obj.turpledemo();
            //Console.WriteLine("ID : " + id);
            //Console.WriteLine("ID : " + name);

            Console.WriteLine(obj.localfunction(20));
            Console.ReadLine();
        }
    }
}
