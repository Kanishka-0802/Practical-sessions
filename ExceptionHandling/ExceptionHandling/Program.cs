using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ExceptionHandling
{
    internal class Program
    {
        public static void MethodDivide()
        {
            try
            {
                int x, y, z;
                Console.WriteLine("Enter two numbers : ");
                x = Convert.ToInt32(Console.ReadLine());
                y = Convert.ToInt32(Console.ReadLine());

                z = x / y;
            }
            catch (DivideByZeroException e1)
            {
                //throw new Exception($"Exception occured while divide by 0 {e1.Message}\n Source :{e1.Message}");
                throw new Exception($"Exception caught in method divide occured while divide by 0 {e1.Message}\n Source:{e1.Source}");
                throw e1;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            finally
            {
                Console.WriteLine("End of the Program.");
            }


        }

        static void Main(string[] args)
        {
            try
            {
                MethodDivide();
            }
            catch (Exception e)
            {
                Console.WriteLine($"Exception caught in main .{e.Message}");
            }
            Console.ReadLine();
        }
    }
}
