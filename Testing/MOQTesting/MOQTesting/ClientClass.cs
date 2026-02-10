using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOQTesting
{
    public class Client
    {
        IMath math;
        public Client(IMath m)
        {
            math = m;
        }
        public string AddClient(int x,int y)
        {
            return math.Add(x,y);
        }
    }
}
