using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppIndex
{

    //class Studentmarks
    //{
    //    private int[] marks = new int[5];
    //    public int this[int index]
    //    {
    //        get
    //        {
    //            if (index < 0 || index >= marks.Length)
    //            {
    //                Console.WriteLine("InValid Index! Returning -1");
    //                return -1;
    //            }
    //            return marks[index];
    //        }
    //        set
    //        {
    //            if (index < 0 || index >= marks.Length)
    //            {
    //                Console.WriteLine("Invalid Index! Cannot set value.");
    //            }
    //            else
    //            {
    //                marks[index] = value;
    //            }
    //        }
    //    }
    //    public void DisplayMarks()
    //    {
    //        Console.WriteLine("Marks of Students : ");
    //        for (int i = 0; i < marks.Length; i++)
    //        {
    //            Console.WriteLine($"Student {i + 1}:{marks[i]}");
    //        }
    //    }
    //}
        internal class Program
        {
            static void Main(string[] args)
            {
            //Studentmarks studentmarks = new Studentmarks();
            //studentmarks[0] = 90;
            //studentmarks[1] = 89;
            //studentmarks[2] = 77;
            //studentmarks[3] = 78;
            //studentmarks[4] = 56;
            ////error
            //studentmarks[5] = 10;
            //for(int i = 0; i < 5; i++)
            //{
            //    Console.WriteLine($"Marks of Student {i+1} : " + studentmarks[i]);
            //}
            //Console.WriteLine("Student 6 Mark " + studentmarks[5]);
            //studentmarks.DisplayMarks();

            EmployeeList_withIndex employeelist = new EmployeeList_withIndex();
            Console.WriteLine("Employee[2] : " + employeelist[8]);
            employeelist[8] = "kanishka";
            Console.WriteLine($"Employee[2] :  {employeelist[8]}");
            Console.WriteLine(""
            
            Console.ReadLine();
            }
        }
    }
