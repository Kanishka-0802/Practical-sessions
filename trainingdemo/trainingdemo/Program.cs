using System;

namespace trainingdemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Arrays
            int[] myarray = { 1, 2, 3, 4, 5 };
            foreach (int num in myarray)
            {
                Console.WriteLine(num + " ");
            }

            // Inheritance
            Dog dog = new Dog();
            dog.Speak();

            // Exception Handling
            int n = 9;
            int m = 0;
            try
            {
                int res = n / m;
                Console.WriteLine(res);
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Cannot divide by zero!");
            }

            Car car = new Car();
            car.Speed = 400;
            Console.WriteLine("Car speed : "+car.Speed);


            List<int> nums = new List<int>();
            nums.Add(1);
            nums.Add(2);
            nums.Add(3);
            nums.Add(4);
            nums.Add(5);
            foreach (int num in nums)
            {
                Console.WriteLine(num + " ");
            }

            Console.ReadLine();
        }
    }
    

    public class Animal
    {
        public virtual void Speak()
        {
            Console.WriteLine("Animal class");
        }
    }

    public class Dog : Animal
    {
        public override void Speak()
        {
            Console.WriteLine("Woofff");
        }
    }

    public class Car
    {
        private int speed;
        public int Speed
        {
            get { return speed; }
            set {
                if (value >= 0) 
                    speed = value; 
                else 
                    Console.WriteLine("Speed cannot be negative!"); }
            
        }
    }
}
