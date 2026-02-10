using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsDemo
{
    public class Employee
    {
        public int EmpId {  get; set; }
        public string Name { get; set; }
        public string Dept { get; set; }
        public decimal Salary { get; set; }

    }
    internal class ArrayListwithComplexType
    {
        static void Main(string[] args)
        {
            Employee employee = new Employee();
            //Console.WriteLine("Enter the Employee Id,Name and Dept");
            //employee.EmpId = Convert.ToInt32(Console.ReadLine());
            //employee.Name = Console.ReadLine();
            //employee.Dept=Console.ReadLine();

            ArrayList employeeList = new ArrayList();
            employeeList.Add(new Employee { EmpId = 1, Name = "indhu", Dept = "IT" });
            employeeList.Add(new Employee { EmpId = 2, Name = "madhu", Dept = "Cse", Salary = 67890.88m });
            employeeList.Add(new Employee { EmpId = 2, Name = "luxshaya", Dept = "cse-B", Salary = 89000.88m });


            while (true)
            {
                Console.WriteLine("\n Employee Protal");
                Console.WriteLine("1. Add New Employee");
                Console.WriteLine("2.Display all Employees");
                Console.WriteLine("3.Search by Id");
                Console.WriteLine("4.Remove Employee");
                Console.WriteLine("5.Sort Employees by Salary");
                Console.WriteLine("6.Reverse Employee List");
                Console.WriteLine("7.Exit");
                Console.WriteLine("Enter your choice:");
                int choice = Convert.ToInt32(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Enter the Employee Id,Name and Dept");
                        employee.EmpId = Convert.ToInt32(Console.ReadLine());
                        employee.Name = Console.ReadLine();
                        employee.Dept = Console.ReadLine();
                        employeeList.Add(employee);
                        break;
                    case 2:
                        Console.WriteLine("\n Employee Details :");
                        foreach (Employee emp in employeeList)
                        {
                            Console.WriteLine($"Id :{emp.EmpId},Name :{emp.Name},Dept:{emp.Dept},Salary:{emp.Salary}");
                        }
                        break;
                    case 3:
                        Console.WriteLine("Enter Employee Id to search");
                        int searchId = Convert.ToInt32(Console.ReadLine());
                        Employee foundemp = null;
                        foreach (Employee emp in employeeList)
                        {
                            if (emp.EmpId == searchId)
                            {
                                foundemp = emp;
                                break;
                            }
                            if (foundemp != null)
                            {
                                Console.WriteLine($"Found Employee: Id : {foundemp.EmpId}, Name : {foundemp.Name}, Dept :{foundemp.Dept}, Salary :{foundemp.Salary}");

                            }
                            else
                            {
                                Console.WriteLine("Employee not found ");
                            }
                        }
                        break;
                    case 4:
                        Console.WriteLine("Enter Employee Id to remove");
                        int removeId = Convert.ToInt32(Console.ReadLine());
                        Employee empToRemove = null;
                        foreach (Employee emp in employeeList)
                        {
                            if (emp.EmpId == removeId)
                            {
                                empToRemove = emp;
                                break;
                            }
                        }
                        if (empToRemove != null)
                        {
                            employeeList.Remove(empToRemove);
                            Console.WriteLine("Employee removed Successfully!");
                        }
                        break;
                    case 5:
                        employeeList.Sort(new SalaryComparer());
                        Console.WriteLine("Employees sorted by Salary:");
                        foreach (Employee emp in employeeList)
                        {
                            Console.WriteLine($" Id : {emp.EmpId}, Name : {emp.Name}, Dept :{emp.Dept}, Salary :{emp.Salary}");

                        }

                        break;
                    case 6:
                        employeeList.Reverse();
                        Console.WriteLine("Employees in Reverse Order :");
                        foreach (Employee emp in employeeList)
                        {
                            Console.WriteLine($" Id : {emp.EmpId}, Name : {emp.Name}, Dept :{emp.Dept}, Salary :{emp.Salary}");

                        }
                        break;
                    case 7:
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Invalid Entry");
                        break;
                }
                Console.ReadLine();
            }
        }
        public class SalaryComparer : IComparer
        {
            public int Compare(object x, object y)
            {
                return ((Employee)x).Salary.CompareTo(((Employee)y).Salary);
            }

        }
    }
}
