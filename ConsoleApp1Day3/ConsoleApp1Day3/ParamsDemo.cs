using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1Day3
{
    internal class ParamsDemo
    {
        static void Main(string[] args)
        {
            Console.WriteLine(SumOfIntegers(10, 20));
            Console.WriteLine(SumOfIntegers(11, 12,13,14));
            Console.WriteLine(SumOfIntegers(1,2,3,4,5,6));
            Console.WriteLine(SumOfIntegers(20));
            Console.ReadLine();

        }
        static int SumOfIntegers( params int[] nums)
        {
            int sum = 0;
            foreach (int num in nums)
            {
                sum += num;
            }
            return sum;
        }
    }
}
