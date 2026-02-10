using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodOverriding
{
    public class CreditCardPayment:PaymentMethod
    {
        //public override string Provider => base.Provider;
        public override string Provider => "Credit Card Provider .";
        public override bool ProcessPayment(decimal amount)
        {
            base.ProcessPayment(788);
            if(amount>0 && amount <= 6000)
            {
                Console.WriteLine($"Processing credit card payment of {amount:C} through {Provider}.");
                return true;
            }
            else
                return false;
        }

    }
}
