using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Services;
using System.Text;
using System.Threading.Tasks;

namespace DemoConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // -----------------------practise 1----------------------

            //int num1 = 5;
            //int num2 = 10;
            //float avg_score = 45.6f;
            //double precise_value = 1234.456787654;
            //decimal money_amount = 1234567890.78m;
            //int total = num1 + num2;
            //char ch = 'A';
            //string message = " starting a new journey!!!!";
            //Console.WriteLine("Num1 is : " + num1);
            //Console.WriteLine("Num2 is : " + num2);
            //Console.WriteLine($"Average value is {avg_score}");
            //Console.WriteLine("Money Amount is {0}", money_amount);
            //Console.WriteLine("Num1 is {0} and Num2 is {1} \n Total = {2} ", num1, num2, total);
            //Console.WriteLine($"Grade is :{ch}  \n message = {message}");
            //Console.ReadLine();


            //------------------practise2-----------------

            //string Firstname, Lastname,gender;
            //char grade;
            //int age,score1,score2,score3;
            //Console.WriteLine("Enter  the firstname,lastname,gender, age,grade,score1,score2,score3");
            //Firstname = Console.ReadLine();
            //Lastname = Console.ReadLine();
            //gender = Console.ReadLine();
            //age = Convert.ToInt16(Console.ReadLine());
            //grade=Convert.ToChar(Console.ReadLine());
            //score1 = Convert.ToInt16(Console.ReadLine());
            //score2 = Convert.ToInt16(Console.ReadLine());
            //score3 = Convert.ToInt16(Console.ReadLine());
            //Console.WriteLine("Student Info \n ");
            //Console.WriteLine("************************ \n");
            //Console.WriteLine("FullName : " + Firstname + Lastname);
            //Console.WriteLine("Gender : "+gender);
            //Console.WriteLine("Age : " + age);
            //Console.WriteLine("Grade : " + grade);
            //Console.WriteLine("Score 1 : " + score1);
            //Console.WriteLine("Score 2 : "+ score2);
            //Console.WriteLine("Score 3 : " + score3);
            //Console.ReadLine();




            //-------------------practise 3--------------------------

            //int num = 100;
            //double value = num;
            //Console.WriteLine($"num = {num}\n Value = {value}");
            //double pi = 3.14;
            //int pieee = (int)pi;
            //Console.WriteLine($"pi ={pi}\n pieeeee = {pieee}");
            //Console.ReadLine();


            //-----------------------practise 4---------------------------
            //int a = 100;
            //int b = a;
            //Console.WriteLine($"a = {a} b = {b}");
            //b = 120;
            //Console.WriteLine($"a = {a} b = {b}");
            //Console.ReadLine();


            //--------------------------practise 5--------------------------

            //string[] names = { "kani", "nishka" };
            //string[] copynames = names;
            //Console.WriteLine($"name[0] = {names[0]} name[1] = {names[1]}");
            //copynames[1] = "mano";
            //Console.WriteLine($"name[0] = {names[0]} name[1] = {names[1]}");
            //Console.ReadLine();

            //----------------------practise 6-------------------------------

            //int employeeId;
            //string employeeName,designation;
            //decimal salary;
            //Console.WriteLine("employeeId,employeeName,designation,salary");
            //employeeId =Convert.ToInt32(Console.ReadLine());
            //employeeName = Console.ReadLine();
            //designation = Console.ReadLine();
            //salary = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("***********");
            //Console.WriteLine("Id : " + employeeId);
            //Console.WriteLine("Name : "+ employeeName);
            //Console.WriteLine("Designation : "+designation);
            //Console.WriteLine("Salary : " + salary);

            //Console.ReadLine();

            // ------------------------------------operators  practise 7-----------------------------------

            //Console.WriteLine("Choose option Here..........\n 1.Add \n 2.Subtract \n 3.multiply \n 4.divide");
            //int choice = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Enter a Num1 : ");
            //int num1 = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Enter a Num2 : ");
            //int num2 = Convert.ToInt32(Console.ReadLine());
            //switch (choice)
            //{
            //    case 1:
            //        Console.WriteLine("Addition : " + (num1 + num2));
            //        break;
            //    case 2:
            //        Console.WriteLine("Subtraction : " + (num1 - num2));
            //        break;
            //    case 3:
            //        Console.WriteLine("Multiplication : " + (num1 * num2));
            //        break;
            //    case 4:
            //        if (num2 != 0)
            //        {
            //            Console.WriteLine("Division : " + (num1 / num2));
            //        }
            //        else
            //        {
            //            Console.WriteLine("Error : Division by zero is not allowed");

            //        }
            //        break;


            //    default:
            //        Console.WriteLine("Invalid");
            //        break;

            //        Console.ReadLine();

            //}





            // ---------------------------------practise assignment 1-------------------------------------

            //Console.WriteLine("Enter a years of experience : ");
            //int year = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Enter a salary : ");
            //decimal salary = Convert.ToInt32(Console.ReadLine());

            //decimal finalsal = 0;


            //if (year < 5)
            //{
            //    decimal bonus = (salary * 5) / 100;
            //    finalsal = salary + bonus;
            //}
            //else if(year>5 && year < 10)
            //{
            //    decimal bonus = (salary * 10) / 100;
            //    finalsal = salary + bonus;
            //}
            //else
            //{
            //    decimal bonus = (salary * 20) / 100;
            //    finalsal = salary + bonus;
            //}
            //Console.WriteLine(finalsal);
            //Console.ReadLine();



            // ----------------------------------practise assignment 2-------------------------------------

            Console.WriteLine("Enter a StudentName,Marks");

            String StudentName = Console.ReadLine();
            int marks = Convert.ToInt32(Console.ReadLine());
            if (marks >= 90)
            {
                Console.WriteLine("Grade is A+");
            }
            else if (marks >= 80 && marks <= 89)
            {
                Console.WriteLine("Grade is A");
            }
            else if (marks >= 70 && marks <= 79)
            {
                Console.WriteLine("Grade is B");
            }
            else if (marks >= 60 && marks <= 69)
            {
                Console.WriteLine("Grade is C");
            }
            else if (marks >= 50 && marks <= 59)
            {
                Console.WriteLine("Grade is D");
            }
            else
            {
                Console.WriteLine("Fail");
            }
            Console.ReadLine();



            // ------------------- practise assignment 3----------------------


            //Console.WriteLine("Enter a Amount : ");

            //int amount =Convert.ToInt32(Console.ReadLine());
            //int  discount = 0;

            //if (amount > 5000)
            //{
            //    discount = (amount * 20) / 100;
            //    int finalamt = amount - discount;
            //    Console.WriteLine("After discount the amount is : " + finalamt);

            //}
            //else if(amount>1000 &&  amount < 5000)
            //{
            //    discount = (amount * 10) / 100;
            //    int finalamt = amount - discount;
            //    Console.WriteLine("After discount the amount is : " + finalamt);
            //}
            //else
            //{
            //    Console.WriteLine("No discount");
            //    Console.WriteLine("The Amount is : " + amount);
            //}
            //Console.ReadLine();




            //--------------practise assignment 4 ------------------

            //Console.WriteLine("Enter a Password : ");
            //string password = Console.ReadLine();
            //if (password.Length > 10)
            //{
            //    Console.WriteLine("Password Strength : Strong");

            //}
            //else if (password.Length >=6 && password.Length <=10)
            //{
            //    Console.WriteLine("Password Strength : Medium");
            //}
            //else
            //{
            //    Console.WriteLine("Password Strength : Weak");
            //}
            //Console.ReadLine();


            //---------------------------practise assignment 5---------------------

            //Console.WriteLine("Enter bill amount : ");
            //int amount = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Enter  total people : ");
            //int people = Convert.ToInt32(Console.ReadLine());
            //int gst = 5;
            //int service = 10;
            //int tax = gst + service;
            //if(amount > 1000)
            //{
            //    int gst_servicecharge = (1000 * tax) / 100;
            //    int final = amount + gst_servicecharge;
            //    Console.WriteLine("Amount each person should pay : "+ (final/people));

            //}
            //else
            //{
            //    Console.WriteLine("should not pay the tax.");
            //}
            //Console.ReadLine();

            //  ----------------practise assignment 6-----------------

            //Console.WriteLine("Enter the Age : ");
            //int age = Convert.ToInt16(Console.ReadLine());
            //Console.WriteLine("Enter the Showtime (24 hrs format) : ");
            //int time = Convert.ToInt16(Console.ReadLine());
            //if(age>=12 && time >18)
            //{
            //    Console.WriteLine("Ticket Price : 300");

            //}
            //else if(age >=12 && time < 18)
            //{
            //    Console.WriteLine("Ticket Price : 250");
            //}
            //else
            //{
            //    Console.WriteLine("Ticket Price : 150");
            //}
            //Console.ReadLine();



            //-------------------------practise assignment 7----------------------------


            //Console.WriteLine("Enter light color : ");
            //string color = Console.ReadLine();

            //if (color == "Red" || color == "red")
            //{
            //    Console.WriteLine("Action : Stop");
            //}
            //else if (color == "Yellow" || color == "yellow")
            //{
            //    Console.WriteLine("Action : Get Ready");
            //}
            //else if(color =="Green" || color == "green")
            //{
            //    Console.WriteLine("Action : Go");
            //}
            //else
            //{
            //    Console.WriteLine("Invalid color");
            //}

            //Console.ReadLine();

            // ------------------practtise assignment 8-------------

            //int[] numberArray = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //Console.WriteLine($"{numberArray[0]}");

            ////for (int i = 0; i < numberArray.Length; i++)
            ////{
            ////    Console.WriteLine(numberArray[i]);
            ////}

            //foreach (int number in numberArray)
            //{
            //    Console.WriteLine(number);
            //}

            //string[] employeeNames = new string[5];
            //for (int i = 0; i < employeeNames.Length; i++)
            //{
            //    employeeNames[i] = Console.ReadLine();
            //}

            //Console.WriteLine(" Employee Names are \n");
            //foreach (string name in employeeNames)
            //{
            //    Console.WriteLine(name);
            //}
            //Console.ReadLine();
        }
    }
}
