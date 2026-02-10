using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using static System.Console;


namespace EmployeeDetails
{
    internal class Program
    {
        static void Main(string[] args)
        {
            WriteLine("------Employee Management System------");
            while (true)
            {
                WriteLine("\n 1.Add-Employee");
                WriteLine("\n 2.Update-Employee");
                WriteLine("\n 3.View-Employees");
                WriteLine("\n 4.Deactivate Employee");
                WriteLine("\n 5.Export Employee Report to CSV");
                WriteLine("\n 6.Exit");
                string emp = ReadLine();
                switch (emp)
                {
                    case "1":
                        WriteLine("----Inserting the Data----");
                        WriteLine("Enter Id : ");
                        int id = Convert.ToInt32(ReadLine());
                        WriteLine("Enter Name :");
                        string name = ReadLine();
                        WriteLine("Enter towerId :");
                        int tid = Convert.ToInt32(ReadLine());
                        WriteLine("Enter gradeId : ");
                        int gid = Convert.ToInt32(ReadLine());
                        WriteLine("Enter Dateofjoin(yyyy-mm-dd) : ");
                        DateTime doj = Convert.ToDateTime(ReadLine());
                       
                        Employee.AddEmployee(id, name, tid, gid, doj);
                        break;

                        case "2":
                        WriteLine("----Update the data----");
                        WriteLine("Enter Id : ");
                        int e_id = Convert.ToInt32(ReadLine());
                        WriteLine("Enter GradeId : ");
                        int g_id = Convert.ToInt32(ReadLine());
                        WriteLine("Enter TowerId : ");
                        int t_id = Convert.ToInt32(ReadLine());
                        Employee.UpdateEmployee(e_id, g_id, t_id);
                        break;

                            case "3":
                        
                            WriteLine("----Display the Employee Details----");
                            Employee.GetEmployee();

                        break;
                        case "4":
                        WriteLine("Enter Id to Deactivate : ");
                        int d_id = Convert.ToInt32(ReadLine());
                        Employee.DeactivateEmployee(d_id);
                        break;

                        case "5":
                        Employee.ExporttoCsv();

                        break;
                        case "6":
                        return;

                        default:
                        WriteLine("Invalid");
                        break;




                }

            }

           ReadLine();
        }
    }
}
