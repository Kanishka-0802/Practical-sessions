using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppIndex
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string Gender { get; set; }
    }
    internal class EmployeeList_withIndex
    {
        List<Employee> employeelist = new List<Employee>()
        {
            new Employee(){EmployeeId=8,EmployeeName="meerab",Gender="Female"},
            new Employee(){EmployeeId=9,EmployeeName="Murtasim",Gender="Male"},
            new Employee(){EmployeeId=10,EmployeeName="Meesim",Gender="Female" }
        };
        public string this[int empid]
        {
            get
            {
                return employeelist.FirstOrDefault(e=>e.EmployeeId==empid)?.EmployeeName;
            }
            set
            {
                employeelist.FirstOrDefault(e=>e.EmployeeId==empid).EmployeeName = value;
            }
        }
        public int this[string employeename]
        {
            get
            {
                return (int)employeelist.FirstOrDefault(e => e.EmployeeName == employeename)?.EmployeeId;
            }
            set
            {
                employeelist.FirstOrDefault(e => e.EmployeeName == employeename).EmployeeId = value;
            }
        }
    }
}
