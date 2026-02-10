using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestingAssignment
{
     public class AsynchronousMethod
    {
        public async Task<int> GetMarksAsync()
        {
            await Task.Delay(100);
            return 90;
        }
    }
}
