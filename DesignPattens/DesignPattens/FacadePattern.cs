using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPattens
{
    internal class Login
    {
        public void CheckUser()
        {
            Console.WriteLine("Login Method Called.");
        }
    }
    internal class Product
    {
        public void AddtoCart()
        {
            Console.WriteLine("Item is added to Cart");

        }
    internal class MakePayment
        {
            public void ProcessPayment()
            {
                Console.WriteLine("Payment is Processing.");
            }
        }
    internal class SendEmail
        {
            public void MailUser()
            {
                Console.WriteLine("Send Email to User");
            }
        }
   public   class FacadePattern
        {
            Login l;
            Product p;
            MakePayment m;
            SendEmail s;
            public FacadePattern()
            {
                l = new Login();
                p = new Product();
                m = new MakePayment();
                s = new SendEmail();
            }
            public void BuyProduct()
            {
                l.CheckUser();
                p.AddtoCart();
                m.ProcessPayment();
                s.MailUser();
            }

        }
    }


}
