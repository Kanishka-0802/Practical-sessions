using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace MethodOverloading
{
    public  class OverLoading
    {
        public void GetEmployeeInfo(int id)
        {
            Console.WriteLine("Employee id : " + id);
        }
        public void GetEmployeeInfo(string name)
        {
            Console.WriteLine("Employee name : " + name);
        }
        public void GetEmployeeInfo(int id,string name )
        {
            Console.WriteLine("Employee id : " + id+ "   Employee name : " + name);
        }
        public void GetEmployeeInfo(string name ,int id)
        {
            Console.WriteLine("Employee name : " + name+"   Employee id : " + id);
        }
    }
}
