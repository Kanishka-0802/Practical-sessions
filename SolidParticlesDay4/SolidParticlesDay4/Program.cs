using SolidParticlesDay4;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity;
using static System.Console;

namespace SolidParticlesDay4
{

    // --------------------------------SRP-------------------------------------------------- 
    //public class Invoice
    //{
    //    public  void GenerateInvoice()
    //    {
    //        WriteLine("Invoice is generated.");
    //    }

    //}
    //class Email
    //{
    //    public void SendEmail()
    //    {
    //        WriteLine("Email is sent.");
    //    }
    //}
    //class DatabaseSystem 
    //{
    //    public void SaveToDatabase()
    //    {
    //        WriteLine("Data is saved to DataBase System.");
    //    }
    //}

    //------------------------------------OCP---------------------------------------
    //public interface IDiscount
    //{
    //     decimal GetDiscount();


    //}
    //public class VIPDiscount : IDiscount
    //{
    //    public decimal GetDiscount()
    //    {
    //        return 0.8m;
    //    }
    //}
    //public class EmployeeDiscount : IDiscount
    //{
    //    public decimal GetDiscount()
    //    {

    //        return 0.5m;
    //    }
    //}
    //public class NoDiscount : IDiscount
    //{
    //    public decimal GetDiscount()
    //    {

    //        return 0.1m;
    //    }
    //}
    //public class DiscountService
    //{
    //    private readonly IDiscount discount;
    //    public DiscountService(IDiscount discount)
    //    {
    //        this.discount = discount;
    //    }
    //    public decimal ApplyDiscount(decimal amount)
    //    {
    //        return amount * discount.GetDiscount();
    //    }

    //}




    //--------------------------------------------------LSP------------------------------------------------


    //public abstract class EmployeeBase
    //{
    //    public int Empid { get; set; }
    //    public string Empname { get; set; }
    //    public string EmpDept { get; set; }
    //    public abstract decimal GetBonus(decimal salary);

    //}

    //public class PermanentEmployee : EmployeeBase
    //{
    //    public override decimal GetBonus(decimal salary)
    //    {
    //        return salary * 0.20m;
    //    }
    //}

    //public class ContractEmployee : EmployeeBase
    //{
    //    public override decimal GetBonus(decimal salary)
    //    {
    //        throw new NotImplementedException("Contract employee doesn't get bonus");
    //    }
    //}


    //-----------------------------------ICP-----------------------------------


    //public interface IWork
    //{
    //    void Work();
    //}
    //public interface IEat
    //{
    //    void Eat();
    //}
    //public interface IManageTeam
    //{
    //    void ManageTeam();
    //}
    //public class Worker : IWork, IEat
    //{
    //    public void Work()
    //    {
    //        WriteLine("The Worker will do her Work. ");
    //    }
    //    public void Eat()
    //    {
    //        WriteLine("The Worker will Eat her lunch. ");
    //    }
    //}
    //    public class Manager : IWork, IEat, IManageTeam
    //    {
    //        public void Work()
    //        {
    //            WriteLine("The Worker will do her Work. ");
    //        }
    //        public void Eat()
    //        {
    //            WriteLine("The Worker will Eat her lunch. ");
    //        }
    //        public void ManageTeam()
    //        {
    //            WriteLine("The Manager will Monitor the Team.");
    //        }
    //    }



    //--------------------------------------DIP------------------------------------

    //public interface IDataBase
    //{
    //    void save();
    //}
    //public interface IProcess
    //{
    //    void process();
    //}
    //public class sqldatabase:IDataBase
    //{
    //    public void save()
    //    {
    //        Console.WriteLine("Saving to SQL");
    //    }
    //}

    //public class OrderProcessor
    //{

    //    private readonly IDataBase database;
    //    public OrderProcessor(IDataBase database)
    //    {
    //        this.database = database;
    //    }

    //    public void Process()
    //    {
    //        database.save();
    //    }
    //}
    internal class Program
    {
            static void Main(string[] args)
            {
            //--------------------------SCP-----------------------------

            //Invoice invoice = new Invoice();
            // invoice.GenerateInvoice();
            //Email email = new Email();
            // email.SendEmail();
            // DatabaseSystem data = new DatabaseSystem();
            // data.SaveToDatabase();
            // ReadLine();

            //---------------------------OCP--------------------------------


            //DiscountService emp = new DiscountService(new EmployeeDiscount());
            //WriteLine("The Employee Discount is : " + emp.ApplyDiscount(2000));

            //DiscountService vip = new DiscountService(new VIPDiscount());
            //WriteLine("The VIP Discount is : " + vip.ApplyDiscount(1000));

            //DiscountService no = new DiscountService(new NoDiscount());
            //WriteLine("The No Discount is : " + no.ApplyDiscount(300));
            // ReadLine();



            //---------------------------LCP--------------------------------

            //EmployeeBase emp = new PermanentEmployee { Empid = 1, Empname = "Kanishka", EmpDept = "AI&DS" };
            //EmployeeBase contract = new ContractEmployee { Empid = 2, Empname = "Priya", EmpDept = "CSE" };
            //WriteLine($"{emp.Empname}  Bonus : {emp.GetBonus(20000)} ");
            //WriteLine($"{contract.Empname}  Bonus : {contract.GetBonus(40000)} ");
            //ReadLine();

            //---------------------------ICP--------------------------------

            //IWork work = new Worker();
            //work.Work();

            //IEat eat = new Worker();
            //eat.Eat();

            //IManageTeam manage = new Manager();
            //manage.ManageTeam();
            //ReadLine();


            //----------------------------------DIP------------------------------------
            //IDataBase data = new sqldatabase();
            //var processor = new OrderProcessor(data);
            //processor.Process();
            //ReadLine();


            //MathClss obj = new MathClss(new service()); //constructor injection

            //MathClss ob = new MathClss();
            //ob.GetInstance = new service(); // property injection

            //ob.show();//method injection


            //IUnityContainer container = new UnityContainer();


            //container.RegisterType<Iservice, service>();
            //var res = container.Resolve<MathClss>();
            //res.show();
            //ReadLine();
            }
    }
}
