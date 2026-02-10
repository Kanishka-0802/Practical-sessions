using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodOverriding
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CreditCardPayment creditcard = new CreditCardPayment();
            creditcard.ProcessPayment(3000);
            creditcard.samplePayment();
 
            //PaymentMethod paymentMethod = new PaymentMethod();
            //paymentMethod.ProcessPayment(3000);
            CashOnDelivery delivery = new CashOnDelivery();
            delivery.ProcessPayment(100);
            Console.ReadLine();

        }
    }
}
