using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOQTesting
{
    public interface DbInter
    {
        List<string> Getdata(string d);
    }
    internal class FakeClass:DbInter
    {
        //stub : Hardcoded Value
        // fake : simplified version of real one
        public List<string> Getdata(string d)
        {
            List<string> st = new List<string>()
            {
                "India","Canada","UK","USA"
            };
            var res = st.Where(c => c.Contains(d)).ToList();
            return res;
        }

    }
}

// mock is readymade way to work with stub and fake
// so that developer can concentrate more on test part instead of sub/fake class
