using Remotingtrn;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace RemotingLib
{
    public class ServiceClass : MarshalByRefObject, IMYinter
    {
        // marshalbyref : represents the class can be called from
        // remote system

        public string Show(string name)
        {
            Console.WriteLine($"Message Recevied from the cline is {name}");
            return $"Hello {name} How Are You!!";
        }

        public string show(string name)
        {

            Console.WriteLine($"Message Recevied from the cline is {name}");
            return $"Hello {name} How Are You!!";
        }
    }
}