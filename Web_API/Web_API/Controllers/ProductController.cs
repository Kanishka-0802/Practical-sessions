using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Web_API.Models;

namespace Web_API.Controllers
{
    public class ProductController : ApiController
    {
        static List<Products> product = new List<Products>()
        {
           new Products{Id=101,Pname="Sugar",Quantity=2,Price=30},
           new Products{Id=102,Pname="Salt",Quantity=5,Price=120},
           new Products{Id=103,Pname="Dal",Quantity=5,Price=300},
        };

    }
}
