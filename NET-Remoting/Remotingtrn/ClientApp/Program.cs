using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Channels.Tcp;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting;
using System.Text;
using System.Threading.Tasks;
using Remotingtrn;

namespace ClientApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TcpChannel channel = new TcpChannel();// i want to communicate using binary format
            ChannelServices.RegisterChannel(channel, false);// register the the path, no security

            // Connect to remote object
            IMYinter ob = (IMYinter)Activator.GetObject(
                typeof(IMYinter),
                "tcp://localhost:8085/Hi");

            Console.WriteLine("Connected to remote object...");
            Console.Write("Enter your name: ");
            string name = Console.ReadLine();

            string result = ob.Show(name);
            Console.WriteLine(result);


            Console.Read();
        }
    }
}