using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppIndex
{
    class Customer
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string PhoneNumber {  get; set; }
        public void DisplayCustomerInfo()
        {
            Console.WriteLine("Customer Id : "+ CustomerId);
            Console.WriteLine("Customer Name : " + CustomerName);
            Console.WriteLine("Customer Email : " + CustomerEmail);
            Console.WriteLine("Customer Phone Number : " + PhoneNumber);
        }

    }
    internal class AutoPropertiesDemo
    {
        static void main(string[] args)
        {
            Customer customer = new Customer();
            Console.WriteLine("Enter the Customer ID,Name,Email,PhoneNumber : ");
            customer.CustomerId=Convert.ToInt32(Console.ReadLine());
            customer.CustomerName = Console.ReadLine();
            customer.CustomerEmail = Console.ReadLine();
            customer.PhoneNumber = Console.ReadLine();
            customer.DisplayCustomerInfo();
            Console.ReadKey();

        }
    }
}
