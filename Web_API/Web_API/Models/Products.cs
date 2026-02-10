using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_API.Models
{
    public class Products
    {
        public int Id { get; set; }
        public string Pname { get; set; }
        public int Quantity { get; set; }
        public int Price {  get; set; }
    }
}