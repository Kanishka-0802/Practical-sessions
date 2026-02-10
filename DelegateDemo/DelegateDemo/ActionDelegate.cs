using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegateDemo
{
    internal class ActionDelegate
    {
        static void Main(string[] args)
        {
            //Example for Action Delegate
            //PrintDelegate printDel  = new PrintDelegate(ConsolePrint); (or)

            PrintNumberDelegate printDel = ConsolePrint;
            printDel(100);

            //ActionDelegate example 2
            Action<int> printAction = ConsolePrint;
            printAction(200);
            //Action Delegate with anonymous method
            Action<string> greet = delegate (string name)
            {
                Console.WriteLine("Hello From Anonymous method " + name);
            };
            greet("Bob");
            Console.ReadLine();
        }

        // example for lambda Expression with Action Delegate

        //Action<string> greet = name =>Console.WriteLine("Hello "+name);

        //greet("Alice");
        
            

    public static void ConsolePrint(int i)
        {
            Console.WriteLine(" ConsolePrint function " + i);
        }
        public static void greetmessage(string name)
        {
            Console.WriteLine("Hello " + name);
        }
        
    }
}
 