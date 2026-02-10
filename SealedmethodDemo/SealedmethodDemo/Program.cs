using SealedmethodDemo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SealedmethodDemo
{
    //    public class Vehicle
    //    {
    //        public virtual void Start()
    //        {
    //            Console.WriteLine("Vehicle : run for pre-run Checks .");
    //        }
    //    }
    //    public class Car : Vehicle
    //    {
    //        public override void Start()
    //        {
    //            base.Start();
    //            Console.WriteLine("Car : Start with key.");
    //        }
    //    }
    //    public class ElectricCar : Car
    //    {
    //        // if you using sealed in this method,you can't able to access because it cannot be inherited and this method should be at last.

    //        public  sealed override void Start()
    //        {
    //            base.Start();
    //            Console.WriteLine("ElectricCar : start with button "); }
    //    }
    //}
    //public class HybridCar : ElectricCar
    //{
    //    public override void Start()
    //    {
    //        base.Start();

    //        Console.WriteLine("HybridCar : start with hybrid system .");

    //    }

    //}
    internal class Program
    {
        static void Main(string[] args)
        {
            //ElectricCar electric = new ElectricCar();
            //electric.Start();
            //HybridCar hybrid = new HybridCar();
            //hybrid.Start();

            int num = 123;
            Console.WriteLine(length();
            Console.ReadLine();
        }
    }
}

