using AbstractClassDemo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractClassDemoDay7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SavingsAccount mysavings = new  SavingsAccount("Kanishka",1000);
            mysavings.Deposit(400);
            mysavings.CalculateInterest();

            CurrentAccount currentAccount = new CurrentAccount("Chandran", 6000);
            currentAccount.Deposit(1000);
            currentAccount.CalculateInterest();

            PersonalDetails personalDetails = new PersonalDetails();
            personalDetails.GetPersonalDetail();
            Console.WriteLine();
            Console.ReadLine();

            
            
        }

    }
}
