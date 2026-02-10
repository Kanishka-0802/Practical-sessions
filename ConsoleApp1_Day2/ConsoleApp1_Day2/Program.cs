using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1_Day2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // -----------------declaration 1D and reverse------------------

            int[] myArray1 = { 1, 2, 3, 4, 5 };

            // declaration and initialization

            //Array.Reverse(myArray1);
            //Console.WriteLine("After reverse the array is : \n");
            //foreach (var items in myArray1)
            //{
            //    Console.Write(items + "\t");
            //}
            //Console.ReadLine();

            //int[] myArray2 = new int[5] { 11, 12, 13, 14, 15 };

            //-----------------declaration and initialization------------------

            int[] myArray3 = new int[5];
            myArray3[0] = 1;
            myArray3[1] = 2;
            myArray3[2] = 3;
            myArray3[3] = 4;
            myArray3[4] = 5;

            // declaration get the input from user and print it
            //int[] myArray4 = new int[5];

            //Console.WriteLine($"Enter {myArray4.Length} numbers : ");

            //for (int i = 0; i < myArray4.Length; i++)
            //{
            //    myArray4[i] = Convert.ToInt32(Console.ReadLine());
            //}
            //Console.WriteLine("The Elements are :  ");
            //foreach(var items in myArray4)
            //{
            //    Console.WriteLine(items);
            //}


            //-------------------------- 2 Dimension Array--------------------------


            //int row, col;
            //Console.WriteLine("Enter the number of row or students : ");
            //row = Convert.ToInt32(Console.ReadLine());
            //col = 5;
            //int [,]Studentmarks = new int[row,col];
            //for(int i = 0; i < row; i++)
            //{
            //    Console.WriteLine($"-----------Enter marks for student{i + 1}-----------");
            //    for(int j = 0; j < col; j++)
            //    {

            //        Console.WriteLine($"Enter marks for subject{j + 1} :");
            //        Studentmarks[i,j] = Convert.ToInt32(Console.ReadLine());

            //    }

            //}
            //Console.WriteLine("----Displaying  the marks of students----");
            //for(int i = 0;i < row; i++)
            //{
            //    Console.WriteLine($"\n Student{i+1} marks are : \n");
            //    int total = 0;
            //    for (int j = 0; j < col; j++)
            //    {
            //        Console.Write(Studentmarks[i,j]+ "\t");
            //        total += Studentmarks[i, j];
            //    }
            //    Console.WriteLine($"\n \n Total marks of student{i + 1}: " + total);
            //}



            //-------------------------jagged array-------------------------

            //int[][] jaggedarray = new int[5][];
            //jaggedarray[0] = new int[2] { 1, 2 };
            //jaggedarray[1] = new int[3] { 5, 2, 3 };
            //jaggedarray[2] = new int[4] { 9, 2, 3, 4 };
            //jaggedarray[3] = new int[5] { 2, 2, 3, 4, 5 };
            //jaggedarray[4] = new int[6] { 8, 2, 3, 4, 5, 6 };

            //for (int i = 0; i < jaggedarray.Length; i++)
            //{
            //    Console.Write("Element ({0}) : ", i + 1);
            //    for (int j = 0; j < jaggedarray[i].Length; j++)
            //    {
            //        Console.Write(jaggedarray[i][j]+"\t");
            //    }
            //    Console.WriteLine();
            //}

            // --------------------jagged array string--------------

            //string[][] members = new string[3][]
            //{
            //    new string[] {"meerab","murtasim" },
            //     new string[] {"meesim","marium","Maabegum" },
            //      new string[] {"Haya","anhwar","wahaj","yumna" },
            //};
            //for (int i = 0; i < members.Length; i++)
            //{
            //    Console.Write("Name List ({0}) : " , i + 1);
            //    for(int j = 0; j < members[i].Length; j++)
            //    {
            //        Console.Write(members[i][j] + "\t");
            //    }
            //    Console.WriteLine();
            //}

            //-------------------creating a new class---------


            //int num1,num2;
            //Calculator calculator = new Calculator();
            //Console.WriteLine("Enter Num1 value : ");
            //num1 = Convert.ToInt16(Console.ReadLine());
            //Console.WriteLine("Enter Num2 value : ");
            //num2 = Convert.ToInt16(Console.ReadLine());
            //calculator.add(num1, num2);
            //calculator.sub(num1, num2);


            //--------------------classes and objects---------------

            //Employee employee1 = new Employee();

            //employee1.employeeAcceptDetails(101, "Kanishka", "Software Engineer");
            //employee1.displayDetails();
            //Employee employee2 = new Employee();

            //employee2.employeeAcceptDetails(102, "Chandran", "Software testing");
            //employee2.displayDetails();

            //Employee employee1 = new Employee();
            //int empId;
            //string empName;
            //string designation;
            //Console.WriteLine("Enter the EmployeeId,Name,Designation");
            //empId=Convert.ToInt32(Console.ReadLine());
            //empName = Console.ReadLine();
            //designation = Console.ReadLine();
            ////employee1.employeeAcceptDetails(name: empName,id: empId, designation: designation);//named parameters
            ////employee1.displayDetails();
            //employee1.employeeAcceptDetails(empId,empName,designation);//named parameters
            //employee1.displayDetails();



            //Employee employee2 = new Employee();

            // int  empId2 = Convert.ToInt32(Console.ReadLine());
            //string empName2 = Console.ReadLine();
            //string designation2 = Console.ReadLine();
            //employee2.employeeAcceptDetails(name: empName2, id: empId2, designation: designation2);
            //employee2.displayDetails();


            // --------------methods with return and args--------------



            // Calculator calculator = new Calculator();
            //Console.WriteLine(calculator.Addition(b: 20, a: 10));
            //int add = calculator.Addition(13, 23);
            //Console.WriteLine(add);
            // calculator.Subtraction(23, 12);



            //calculator.Calculate(20, 10, out int addResult, out int difference, out int productResult, out int divisionResult);
            //Console.WriteLine($"Sum = {addResult}\n Difference = {difference}\n Product = {productResult}\n Division Result = {divisionResult}");

            //-------------------------- practice --------------


            //Employee employee = new Employee();
            //employee.employeeAcceptDetails(101, "kanishka");
            //employee.displayDetails();
            //Employee employee2 = new Employee();
            //employee2.employeeAcceptDetails(102, "chandran", "Manager");
            //employee2.displayDetails();



          
        }
    }
}
