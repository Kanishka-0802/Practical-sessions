using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsDemo
{
    public class InfiniteEmployee:IComparable<InfiniteEmployee>
    {
        public int EmployeeID { get; set; }
        public string Name { get; set; }
        public decimal Salary { get; set; }
        public int Age { get; set; }
        public string Location { get; set; }


        public int CompareTo(InfiniteEmployee other)
        {
            return this.EmployeeID.CompareTo(other.EmployeeID);
        }
    }
    internal class IcomparableDemo
    {
        static void Main(string[] args)
        {
            List<InfiniteEmployee> infiniteEmployees = new List<InfiniteEmployee>();
            infiniteEmployees.Add(new InfiniteEmployee { EmployeeID = 1807018, Name = "Kanishka Chandran", Salary = 37500, Age = 20, Location = "Hyderabad" });
            infiniteEmployees.Add(new InfiniteEmployee { EmployeeID = 1807023, Name = "Deepalakshmi", Salary = 60000, Age = 21, Location = "Hyderabad" });
            infiniteEmployees.Add(new InfiniteEmployee { EmployeeID = 1807004, Name = "keerthi", Salary = 21000, Age = 22, Location = "Hyderabad" });
            infiniteEmployees.Add(new InfiniteEmployee { EmployeeID = 1807000, Name = "R Syeda Mehraj Fatima", Salary = 21000, Age = 23, Location = "Banglore" });
            infiniteEmployees.Add(new InfiniteEmployee { EmployeeID = 1807001, Name = "Humera", Salary = 21000, Age = 24, Location = "Bangalore" });

            Console.WriteLine("Employee Details are ");
            foreach (var emp in infiniteEmployees)
            {
                Console.WriteLine($" EmployeeId : {emp.EmployeeID}, Name : {emp.Name}, Age : {emp.Age}, Location: {emp.Location}");

            }
            infiniteEmployees.Sort();
            Console.WriteLine("\n Employee Details After Sorting By Salary ");
            foreach( var emp in infiniteEmployees)
            {
                Console.WriteLine($" EmployeeId : {emp.EmployeeID}, Name : {emp.Name}, Age : {emp.Age}, Location: {emp.Location}");

            }

            Console.ReadLine();



        }
    }
}
