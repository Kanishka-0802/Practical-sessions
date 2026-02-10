using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdoConnections
{
    internal class Program
    {
        static void Main(string[] args)
        {
         
            ConnectionDemo ob = new ConnectionDemo();
            ob.ShowEmployee();
            ob.AddEmployee();
            ob.DeleteEmployee();


            ob.UpdateEmployee();
            ob.Showprocedure();
            ob.EmpTransaction();
            ob.ShowEmployee();

            DisconnectedDemo demo = new DisconnectedDemo();
            //demo.epp();
            //demo.ShowAllEmployee();
            //demo.SearchEmployee();
            //demo.AddEmployee();
            //demo.DeleteEmployee();
            //demo.UpdateEmployee();
            //demo.FilterEmployee();
            //demo.StoreinXML();
            //demo.changes();



LinqDemo linq1 = new LinqDemo();
            //linq1.demo1();


            Console.ReadLine();
        }
    }
}
