using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppDayConstructor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Department department1 = new Department();
            department1.DisplayDepartmentInfo();

            //Department department2 = new Department(108, "IT", "Hyderabad");
            
            //department.getDepartmentInfo();
           
            //department2.DisplayDepartmentInfo();
            //Department department3 = new Department(department2);

            //department3.DisplayDepartmentInfo();

            Console.ReadLine();
        }
    }
}
