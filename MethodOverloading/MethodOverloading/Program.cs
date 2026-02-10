using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodOverloading
{
    internal class Program
    {
        static void Main(string[] args)
        {
            OverLoading overload = new OverLoading();
            overload.GetEmployeeInfo(22102029);
            overload.GetEmployeeInfo(22102029,"kanishka");
            overload.GetEmployeeInfo("kanishka");
            overload.GetEmployeeInfo("kanishka",22102029);
            Console.ReadLine();
        }
    }
}
