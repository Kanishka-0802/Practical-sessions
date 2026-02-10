using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace FileHandling
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string filepath = "C:\\Users\\kanishkac\\Desktop\\Practice_Session\\FileHandling\\FileHandling\\test.txt";

            //Writing to a file
            using (StreamWriter writer = new StreamWriter(filepath))
            {
                writer.WriteLine("Hello,World!");
                writer.WriteLine("This is Sample Text Page.");
                
            }
            //Reading from a file

            //using (StreamReader reader = new StreamReader(filepath))
            //{
            //    string content = reader.ReadToEnd();
            //    Console.WriteLine("File Content:");
            //    Console.WriteLine(content); 
            //}

            //Appending to a file
            
            using (StreamWriter writer = new StreamWriter(filepath, true))
            {
                writer.WriteLine("Appending to a new line to the file.");
            }


            //Reading a Updated content from a file

            using (StreamReader reader = new StreamReader(filepath))
            {
                string content = reader.ReadToEnd();
                Console.WriteLine("File Updated Content:");
                Console.WriteLine(content);
            }
            Console.ReadLine();
        }
    }
}
