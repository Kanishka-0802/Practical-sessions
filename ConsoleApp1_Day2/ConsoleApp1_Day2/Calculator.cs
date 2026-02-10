using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1_Day2
{
    internal class Calculator
    {
        //------------- practice 1-------------

        //public void add(int a, int b)
        //{
        //    Console.WriteLine("Addition : "+ (a + b));
        //}
        //public void sub(int num1, int num2)
        //{
        //    Console.WriteLine("Subtraction : " + (num1 - num2));
        //}


        //--------------practice 2------------
        //public int Addition(int a, int b)
        //{
        //    int sum = a + b;
        //    int difference = a - b;
        //    return sum;
        //}
        //public void Subtraction(int a, int b)
        //{
        //    Console.WriteLine("Difference : " + (a - b));
        //}


        //----------------- practice 3 ----------------------

        public void Calculate(int num1,int num2,out int addResult,out int difference,out int productResult,out int divisionResult)
        {
            addResult = num1 + num2;
            difference = num1 - num2;
            productResult = num1 * num2;
            divisionResult = num1 / num2;

        }
       


    }
}
