using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace AssignmentDay1
{
   
    partial class Student
    {
        
        public String Name { get; set; }
        public int Age { get; set; }
        public void DisplayDetails(string Name, int Age)
        {
            Console.WriteLine("Name : " + Name);
            Console.WriteLine("Age  : " + Age);

        }
    }


}
