using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1Day3
{
    internal class CallByValueRefdemo
    {
        static void Main(string[] args)
        {
            int a, b;
            a = 10;
            b = 20;
            Console.WriteLine("\n Calling By Value Demo");
            Console.WriteLine("Value of A before calling MethodValue : " + a);
            MethodValue(a);
            Console.WriteLine("After calling MethodValue A value  : " + a);


            Console.WriteLine("\n\n Calling By Reference Demo");
            Console.WriteLine("Value of A before calling MethodRef : " + a);
            MethodRef(ref b);
            Console.WriteLine("After calling MethodRef B value " + b);
            Console.ReadLine();
        }
        
            static void MethodValue(int a)
            {
                a = a + 10;
                Console.WriteLine("Value of A in MethodValue : " + a);
            }
            static void MethodRef(ref int b)
            {
                b = b + 10;
                Console.WriteLine("Value of B in MethodRef : " + b);
            }


        }
    }

