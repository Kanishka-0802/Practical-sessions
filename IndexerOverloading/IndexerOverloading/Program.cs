using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IndexerOverloading
{
    public class EmployeeDirectory
    {
        private String[] EmpNames = { "Aswitha", "Deepa", "Kanishka", "Shalini", "Vaishu" };
        private int[] EmpId = { 1, 2, 3, 4, 5 };
        public string this[int index]
        {
            get { return EmpNames[index]; }
            set { EmpNames[index] = value; }
        }
        public string this[string Empid]
        {
            get
            {
                for (int i = 0; i < EmpId.Length; i++)
                {
                    if (EmpId[i].ToString() == Empid)
                        return EmpNames[i];
                }
                return "Employee Not Found";
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            EmployeeDirectory employeeDirectory = new EmployeeDirectory();
            Console.WriteLine(employeeDirectory[1]);
            Console.WriteLine(employeeDirectory["3"]);
            Console.ReadLine();

        }
    }

}