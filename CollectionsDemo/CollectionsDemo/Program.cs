using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayList arrayList = new ArrayList();
            Console.WriteLine("Initial Capacity " + arrayList.Capacity);
            arrayList.Add("Test Item 1");
            arrayList.Add(true);
            arrayList.Add(15.5);
            arrayList.Add(45);
            Console.WriteLine("Capacity after adding Four Items : " + arrayList.Capacity);
            Console.WriteLine("\nItems in ArrayList are :");
            foreach (var item in arrayList)
            {
                Console.WriteLine(item);
            }
            arrayList.Remove(45);
            Console.WriteLine("\nAfter Removing 45 : ");
            foreach (var item in arrayList)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("Capacity after removing 45 : " + arrayList.Capacity);
            arrayList.Add("chandran");
            arrayList.Add("Manoranjitham");
            arrayList.Add("pravin babu");
            arrayList.Insert(1,"new item at index 1");//(index pos,value)
            Console.WriteLine("\nCapacity after Adding  elements  : " + arrayList.Capacity);
            foreach (var item in arrayList)
            {
                Console.WriteLine(item);
            }
            ArrayList arrayList2 = new ArrayList();

            arrayList2.Add("First Item in ArrayList");
            arrayList2.Add("second Item in ArrayList");
            arrayList.AddRange(arrayList2);

            Console.WriteLine("\nCapacity after Adding 9 elements  : " + arrayList.Capacity);
            ArrayList deptList = new ArrayList() { "IT", "HR", "Admin", "Finance" };
            arrayList.InsertRange(2, deptList);
            Console.WriteLine("After Inserting  the value using InsertRange in deptList");
            foreach (var item in arrayList)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("After adding 13 values capacity : "+arrayList.Capacity);
            Console.WriteLine($"HR is there in arrayList or not ?{arrayList.Contains("HRM")}");
            Console.WriteLine("Total Count : " + arrayList.Count);
            Console.WriteLine($"arrayList[4]  +{ arrayList[4]}");
            //getRange
            ArrayList arrayList3 = arrayList.GetRange(3, 5);

            Console.WriteLine(" arrayList3 value are : ");
            foreach (var item in arrayList2)
            {
                Console.WriteLine(item);
            }
            //Removerange
            Console.WriteLine("After RemoveRange (2,2) ArrayList 3");
            arrayList3.RemoveRange(2, 2);
            foreach (var item in arrayList2)
            {
                Console.WriteLine(item);
            }
            //removeAT
            Console.WriteLine("After RemoveAt(1) ArrayList 3\"");
            arrayList3.RemoveAt(1);
            foreach (var item in arrayList2)
            {
                Console.WriteLine(item);
            }
         
            Console.ReadLine();

        }
    }
}
