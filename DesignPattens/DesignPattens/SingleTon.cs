using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

namespace DesignPattens
{

    internal sealed class SingleTon
    {
        private SingleTon() { }
        static SingleTon s = null;

        public static SingleTon GetInstance
        {
            get
            {
                if (s == null)
                {
                    s = new SingleTon();
                    return s;
                }
                else
                {
                    return s;
                }
            }
        }
        public void method()
        {
            WriteLine("Database Code is Triggered.");

        }
    }
}
