using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Web_API.Controllers
{
    public class ValuesController : ApiController
    {
        // GET api/values
        static List<string> str = new List<string>()
        {
            "Value 1","Value 2","Value 3","Value 4"
        };
        public IEnumerable<string> Get()
        {
            //return new string[] { "value1", "value2" };---
            return str;
        }

        // GET api/values/5
        public string Get(int id)
        {
            //return "value"; ---
            return str[id - 1];
        }

        // POST api/values
        public void Post([FromBody] string value)
        {
            str.Add(value);
        }

        // PUT api/values/5
        public void Put(int id, [FromBody] string value)
        {
            str[id -1]=value;
        }

        // DELETE api/values/5
        public void Delete(int id)
        {
        }
    }
}
