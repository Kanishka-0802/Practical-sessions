using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodOverriding
{
  public class CashOnDelivery:PaymentMethod
    {
        public override string Provider => "Cash On Delivery.";
        public override bool ProcessPayment(decimal amount)
        {
            if (amount > 0 && amount<=1000)
            {
                Console.WriteLine($"Processing cash on delivery payment of {amount:C} through {Provider}.");
                return true;
            }
            else
            {
                Console.WriteLine($"Cash on delivery failed :  Amount exceeds linit or is invalid");
                return false;
            }
                
        }
    }
}
