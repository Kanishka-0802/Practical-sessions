using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppDay4
{
    //example for Single inheritance

    class Person
    {
        string name;
        int age;
        string location;
        public Person(string name,int age,string location)
        {
            this.name = name;
            this.age = age;
            this.location = location;

            Console.WriteLine("Person or Base Class Constructor");

        }
        public void getPersonDetails()
        {
            Console.WriteLine("Enter the name of the Person :");
            name = Console.ReadLine();

            Console.WriteLine("Enter the age of the Person :");
            age = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter the Location of the Person :");
            location = Console.ReadLine();
            DisplayPersonDetail();

        }
        protected void DisplayPersonDetail()
        {
            Console.WriteLine(" Person Information \n ---------------------");
            Console.WriteLine("Name :" + name);
            Console.WriteLine("Age : " + age);
            Console.WriteLine("Location  :  " + location);
        }
    }
    class Employee:Person
    {
        int employeeId;
        string employeeName;
        double employeeSalary;
        string designation;
        public  Employee(String name,int age,string location,int id,string designation,double salary):base(name,age,location) 
        {
            this.employeeId = id;
            this.employeeName = name;
            this.employeeSalary = salary;
            this.designation = designation;
            Console.WriteLine("Employee or Child Constructor");
        }

        public void getEmployeedetails()
        {
            Console.WriteLine("Employee ID : ");
            employeeId=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the name Employee Name : ");
            employeeName =Console.ReadLine();
            Console.WriteLine(" Enter the Employee Salary : ");
            employeeSalary=Convert.ToDouble(Console.ReadLine());
            Console.WriteLine(" Enter the Designation of the Employee : ");
            designation = Console.ReadLine();

            //DisplayEmployeeDetails();
          

        }
        public   void DisplayEmployeeDetails()
        {
            Console.WriteLine("\n ==== Employee Details are ====\n");
            Console.WriteLine($" Id: {employeeId}\n Name :{employeeName}\n Designation : {designation}\n Salary :{employeeSalary}");

        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee employee = new Employee("kanishka",20,"Coimbatore",29,"trainee",30000);
            employee.getPersonDetails();
            // employee.getEmployeedetails();
            //employee.DisplayPersonDetail();
            employee.DisplayEmployeeDetails();

            Console.ReadLine(); 
        }
    }
}
