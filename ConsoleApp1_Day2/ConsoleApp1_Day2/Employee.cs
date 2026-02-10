using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1_Day2
{
    internal class Employee
    {
        private int empId;
        private string empName;
        private string designation;

        public void employeeAcceptDetails(int id,String name,String designation="Jr.Associate")
        {
            this.empId = id; 
            this.empName = name;
            this.designation = designation;


        }
        public  void displayDetails() {
            Console.WriteLine("EmployeeId : " + empId);
            Console.WriteLine("EmployeeName : "+ empName);
            Console.WriteLine("Employee Designation : "+ designation);

        }
    }
}
