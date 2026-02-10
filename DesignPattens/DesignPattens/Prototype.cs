using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPattens
{
    internal class Prototype
    {
        public int property1 {  get; set; }
        public int property2 { get; set; }
        
        public object Clone()
        {
            //copies all data to second object
            return this.MemberwiseClone();//shallow copy
        }
    }
}
