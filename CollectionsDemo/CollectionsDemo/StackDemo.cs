using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsDemo
{
    internal class StackDemo
    {
        static void Main(string[] args)
        {
            Stack stack = new Stack();
            stack.Push("Kanishka");
            stack.Push("A");
            stack.Push(8);
            stack.Push(8.33);
            stack.Push(1);
            Console.WriteLine("Items in Stack:");
            foreach (var item in stack)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("Top item : " + stack.Peek());

            stack.Pop();
            Console.WriteLine("Items in Stack After removing 1st Item :");
            foreach (var item in stack)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("8.33 is the there in stack or not : " + stack.Contains(8.33));
            Console.WriteLine("Total count : " + stack.Count);
            stack.Clear();
            Console.WriteLine("Total count : " + stack.Count);
            Console.ReadLine();

        }
    }
}
