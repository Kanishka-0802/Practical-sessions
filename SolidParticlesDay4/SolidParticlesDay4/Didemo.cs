using System;
using Unity;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidParticlesDay4
{
    interface Iservice
    {
        void Add(int x, int y);
    }
    class service:Iservice
    {
        public void Add(int x, int y)
        {
            Console.WriteLine("The sum is " + (x + y));
        }
    }
    internal class MathClss
    {
        // constructor,methods,property 

        //private readonly Iservice obj;

        // constructor

        //public MathClss(Iservice s)
        //{
        //    obj = s;
        //}

        [Dependency]   // Dependency is  required for Unity to inject into properties.
        public Iservice GetInstance { get; set; }
        public void show()
        {
            // obj.Add(10, 20); //constructor
            GetInstance.Add(10,20);//property

            

        }
    }
  
    
}
