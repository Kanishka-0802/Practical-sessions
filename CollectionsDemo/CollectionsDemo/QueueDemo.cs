using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsDemo
{
    internal class QueueDemo
    {
        static void Main(string[] args)
        {
            Queue queue = new Queue();
            queue.Enqueue("Kanishka");
            queue.Enqueue("A");
            queue.Enqueue(8);
            queue.Enqueue(8.33);
            queue.Enqueue(1);
            Console.WriteLine("Items in Queue:");
            foreach (var item in queue)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("Top item : " + queue.Peek());

            queue.Dequeue();
            Console.WriteLine("Items in Stack After removing 1st Item :");
            foreach (var item in queue)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("kanishka is the there in stack or not : " + queue.Contains("Kanishka"));
            Console.WriteLine("Total count : " + queue.Count);
            queue.Clear();
            Console.WriteLine("Total count : " + queue.Count);
            Console.ReadLine();

        }
    }
}