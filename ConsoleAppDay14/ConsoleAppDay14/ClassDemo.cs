using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppDay14
{
    internal class ClassDemo
    {
        // -----------practice 1-----------------
        //public void OptionalParameter(int x = 10,int y= 20)
        //{
        //    int result = x + y;
        //    Console.WriteLine("SUM : "+result);
        //}
        //public void NamedParameter(int x = 10, int y = 10)
        //{
        //    int result = x + y;
        //    Console.WriteLine("SUM : " + result);
        //}
        //public void NamedParameter()
        //{

        //    Console.WriteLine("Helloo");
        //}


        //---------practice 2-----------
        public delegate void mydelegate(int x);// signature should same
        public void method(int x) // signature should same otherwise it shows error
        {
            Console.WriteLine(x);
        }
       public void delegetemethod()
        {
            mydelegate obj = method;
        }   
    }
}
