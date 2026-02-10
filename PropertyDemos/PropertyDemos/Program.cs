using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PropertyDemos {
    class Student
    {
        private int age;
        private string name;
        private double salary = 45000;
        private string password = "admin123";
        public int Age
        {
            get { return age; }
            set {
                if(value <0 ||  value > 120)
                {
                    throw new Exception("Age should be between 0 to 120");
                }
                age = value; }
        }
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public double Salary
        {
            get { return salary; }
            set { salary = value; }
        }
        public string Password
        {
            //get { return password; }
            set { password = value; }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student();
            //student.Age = 30;

            student.Age = Convert.ToInt32(Console.ReadLine());
            student.Name = "Efa";
            student.Salary = 90000;
            Console.WriteLine("======Student Information=====");
            Console.WriteLine(student.Name);
            Console.WriteLine(student.Salary);
            //Console.WriteLine(student.Password);
            Console.WriteLine(student.Age);
            Console.ReadLine();
        }
    }
}
