using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsDemo
{
    internal class Hashtabledemo
    {
        static void Main(string[] args)
        {
            Hashtable ht = new Hashtable();
            ht.Add(1, "kanishka");
            ht.Add(2, "indhu");
            ht.Add("Location", "Hyderabad");
            ht.Add("eid", 102);
            ht.Add("dept", "AI&DS");
            ht["email"] = "sample@gmail.com";
            ht[56] = "Test Value";
            Console.WriteLine("Hash table values are ");
            Console.WriteLine("First Value : " + ht[1]);
            Console.WriteLine("Count of Hash Table : " + ht.Count);
            Console.WriteLine("The key 56 is Available or not: " + ht.ContainsKey(56));
            Console.WriteLine("The Value sample@gmail.com is Available or not : " + ht.ContainsValue(56));
            ht.Remove(2);
            Console.WriteLine("\n hash table keys are");
            foreach (var item in ht.Keys)
            {
                Console.WriteLine("Key : "+item);
            }

            Console.WriteLine("\n  Hash table Keys and Values are ");
            foreach(DictionaryEntry item in ht)
            {
                Console.WriteLine(item.Key + " - "+item.Value);

            }
            object[] keyArray = new object[ht.Keys.Count];
            ht.Keys.CopyTo(keyArray, 0);
            Console.WriteLine("\n After copying all keys into KeyArray");
            foreach(var item in keyArray)
            {
                Console.WriteLine(item);
            }
            Hashtable ht2 = new Hashtable();
            foreach(DictionaryEntry item in ht)
            {
                ht2[item.Key] = item.Value;
            }
            ht.Clear();
            Console.WriteLine(" After Clearing the hashtable " + ht.Count);
            Console.ReadLine();

        }









    }
}
