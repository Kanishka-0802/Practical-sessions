using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DesignPattens.Product;

namespace DesignPattens
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //------------------------------Singlton--------------------------------------

            //var singleton = SingleTon.GetInstance;
            //singleton.method();

            //-------------------------------FactoryPattern-------------------------------

            //var factory = FactoryPattern.GetInstance(3);
            //var result = factory.Showdata();
            //foreach(var i in result)
            //{
            //    Console.WriteLine(i);
            //}

            //------------------------------Prototype---------------------------

            //user -1
            //Prototype prototype = new Prototype();
            //prototype.property1 = 100;
            //prototype.property2 = 200;
            //Console.WriteLine(prototype.property1);
            //Console.WriteLine(prototype.property2);
            //Console.WriteLine("===================");

            //// user - 2
            ////Prototype prototype1 = prototype;
            ////prototype1.property2 = 500;  // if i use this  the user 1 will  be updated 
            //  // Prototype prototype1= prototype;




            //Prototype prototype1= (Prototype)prototype.Clone();
            //prototype1.property2 = 500;
            //Console.WriteLine(prototype1.property1);
            //Console.WriteLine(prototype1.property2);
            //Console.WriteLine("===================");



            //Console.WriteLine(prototype.property1);
            //Console.WriteLine(prototype.property2);
            //Console.WriteLine("===================");




            //---------------------------Adaptor------------------------------

            //IPrinter p = new ModernPrinter();
            //p.Print("Helloooo Kanishkkkkkkkkkkkaaaaa.");
            //LegacyPrinter o = new LegacyPrinter();
            //IPrinter p2 = new LegacyPrinterAdapter(o);
            //p2.Print("Gooddduuuussssss to Seeee youuuuuuuuuuuuu.");
            //Console.ReadLine();


            //--------------------------Facadepattern-------------------------

            //first
            //Login login = new Login();
            //Product product = new Product();
            //MakePayment makePayment = new MakePayment();
            //SendEmail send = new SendEmail();
            //Console.ReadLine();

            //second
            //FacadePattern ob1 = new FacadePattern();
            //ob1.BuyProduct();
            //Console.ReadLine();

            //--------------------------------Observer Pattern --------------------------------------

            //NotificationService notificationService = new NotificationService();

            //User user1 = new User("Apporv");
            //User user2 = new User("Prince");
            //User user3 = new User("Rathan");
            //User user4 = new User("Satish");

            //notificationService.Subscribe(user1);
            //notificationService.Subscribe(user2);
            //notificationService.Subscribe(user3);
            //notificationService.Subscribe(user4);

            //notificationService.NotifyObservers("Hello Students Happy Week end!");


            //Console.WriteLine("=================");
            //notificationService.Unsubscribe(user4);

            //notificationService.NotifyObservers("Have a Great Day!!!");
            //Console.ReadLine();


            //---------------------------Template-------------------------
            books obj = new onlinedelivary();
            obj.ProcessData();
            Console.WriteLine("==================");
            obj = new physicaldevlivary();
            obj.ProcessData();
            Console.ReadLine();
        }
    }
}
