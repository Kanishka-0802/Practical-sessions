using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;


namespace Threading
{
    internal class Program
    {
        public void method1()
        {
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("Method1 called");
            }
        }
        public void method2()
        {
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("Method2 called");
            }
        }
        static void Main(string[] args)
        {
            Program p = new Program();
            Task task1 = new Task(p.method1);
            task1.Start();
            Task task2 = new Task(p.method2);
            task2.Start();
            Console.ReadLine();

        }
    }
}
