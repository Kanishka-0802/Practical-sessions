using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsDemo
{
    internal class SortedListDemo
    {
        static void Main(string[] args)
        {
            SortedList<int, string> inventory = new SortedList<int, string>();
            inventory.Add(2001, "Sugar-90kg");
            inventory.Add(2002, "Ragi-10kg");
            inventory.Add(2003, "Rice-80kg");
            inventory.Add(2004, "Oil-30L");
            inventory.Add(2005, "Wheat-20kg");
            inventory.Add(2006, "Salt-4kg");
            Console.WriteLine("\n -----Inventory Details-----");
            Console.WriteLine("First Item Code:" + inventory.Keys[0]);
            Console.WriteLine("Last Item Code:" + inventory.Values[inventory.Count - 1]);
            foreach (var item in inventory)
            {
                Console.WriteLine(item);
            }
            //search by key
            Console.WriteLine("Enter the Key to Search :");
            int keyToSearch = Convert.ToInt32(Console.ReadLine());
            if (inventory.ContainsKey(keyToSearch)){
                Console.WriteLine("Item found : " + inventory[keyToSearch]);
            }
            else
            {
                Console.WriteLine("Item not found.");
            }
            //search by value

            Console.WriteLine("Enter the Value to Search :");
            string valueToSearch = Console.ReadLine();
            
                if (inventory.ContainsValue(valueToSearch))
                {
                int index = inventory.IndexOfValue(valueToSearch);
                string value = inventory.Values[index];
                    Console.WriteLine("Item found : " + inventory.IndexOfValue(valueToSearch));
                Console.WriteLine("Item found : " + value);
            }
                else
                {
                    Console.WriteLine("Item not found.");
                }
            //update value
            Console.WriteLine("Enter the key to update the value :");
            int keyToUpdate = Convert.ToInt32(Console.ReadLine());
            string newValue = Console.ReadLine();
            inventory[keyToUpdate]=newValue;
            Console.WriteLine("Updated Value : " + inventory[keyToUpdate]);

            //Remove by Key
            Console.WriteLine("Removing item code 2003");
            inventory.Remove(2004);
            Console.WriteLine(" After Removing item code 2003");
            foreach(var item in inventory)
            {
                Console.WriteLine("Key: " + item.Key + "Value: "+item.Value);
            }
            //Get index of key
            Console.WriteLine("Index of key 2005 " + inventory.IndexOfKey(2005));
            inventory.Clear();

           Console.WriteLine("Total items : "+inventory.Count);
            Console.ReadLine();

        }
    }
}
