using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileHandling
{
    public class Address
    {
        public string City {  get; set; }
        public string Street { get; set; }
        public Address DeepCopy()
        {
            return new Address
            {
                City = this.City,
                Street = this.Street,
            };
        }

    }
    public class Employee
    {
        public string Name {  get; set; }
        public int Age {  get; set; }
        public Address HomeAddress {  get; set; }

    }
    internal class ShallowCopy
    {
    }
}
