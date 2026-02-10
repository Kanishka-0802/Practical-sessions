using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentDay1
{
   partial  class Student
    {public int Id { get; set; }
        public void Display()
        {
            Console.WriteLine("ID:"+Id);
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student();
            student.Display();
            student.DisplayDetails("Kanishka",20);

        }
    }
}
