using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppDayConstructor
{
    internal class Department
    {
        int departmentId;
        string departmentName, deptLocation;
        static Department()
        {
            Console.WriteLine("Static Constructor \n");

        }
        // default constructor 
        public Department()
        {
            departmentId = 22102029;
            departmentName = "AI & DS";
            deptLocation = "Coimbatore";
            Console.WriteLine("Default or parameterless Constructor");
            Console.WriteLine("----------------------------");
           

        }
        // parameterised constructor
        //public Department(int id, string name, string location)
        //{
        //    Console.WriteLine("Parametrised Constructor");
        //    Console.WriteLine("------------------------");
           
        //    this.departmentId = id;
        //    this.departmentName = name;
        //    this.deptLocation = location;
            
        //}

        //public Department(Department dept)
        //{
        //    Console.WriteLine("Copy Constructor");
        //    Console.WriteLine("------------------------");
            
        //    this.departmentId = 111;
        //    this.departmentName = "HR";
        //    this.deptLocation = dept.deptLocation;

        //}

        public void getDepartmentInfo()
        {
          
            Console.WriteLine("Enter the DepartmentId : ");
            departmentId = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the DepartmentName : ");
            departmentName =Console.ReadLine();
            Console.WriteLine("Enter the Department Location  : ");
            deptLocation= Console.ReadLine();

        }
    
        public void DisplayDepartmentInfo()
        {
            Console.WriteLine("Department Details :");
            Console.WriteLine("Id : " + departmentId);
            Console.WriteLine("Name : "+departmentName);
            Console.WriteLine("Location : " + deptLocation);

        }
    }
}
