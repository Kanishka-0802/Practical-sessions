using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppDay14
{
    public class Csharp7
    {
        public (int,string) turpledemo()
        {
            // using tuple we can return multiple values.
            int id = 100;
            string name = "Meerab";
            return (id,name);

        }

        //-----------------practice----------
        //string s1 = "123";
        //string s2 = null;
        //string s3 = "abc";

        //int a = int.Parse(s1);          // ✅ 123
        //int b = Convert.ToInt32(s1);    // ✅ 123

        //int c = int.Parse(s2);          // ❌ ArgumentNullException
        //int d = Convert.ToInt32(s2);    // ✅ 0

        //int e = int.Parse(s3);          // ❌ FormatException
        //int f = Convert.ToInt32(s3);    // ❌ FormatException


        // --------------practice---------
        //pattern matching
        public void outdemo()
        {
            object shape = 123;
            switch (shape)
            {
                case int n when n > 0:
                    Console.WriteLine("Positve Number");
                    break;
                case string s when s == "Square":
                    Console.WriteLine("It is a Square.");
                    break;
                default:
                    Console.WriteLine("Invalid");
                    break;
            }
        }



        // --------------practice---------------------------------------
        //    public void Readability()
        //{
        //    int x = 10_000_000;
        //    Console.WriteLine(x);
        //}

        //public string localfunction(int x)
        //{
        //    string greatest(int num)
        //    {
        //        if (x > 10)
        //        {
        //            return "x is greater";
        //        }
        //        else

        //            {
        //                return "x is not  greater";
        //            }

        //    }
        //    return greatest(x);
        //}

        public void throwexpression()
        {

        }

    }
}
