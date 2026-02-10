using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Web_API.Models;

namespace Web_API.Controllers
{
    public class PersonController : ApiController
    {
        static List<Person> persons = new List<Person>() {
            new Person{Id=1,Person_Name="Ates karahan",Person_Job="Architecture",Gender="Male"},
            new Person{Id=2,Person_Name="Mercan",Person_Job="Architecture",Gender="Female"},
            new Person{Id=3,Person_Name="Cemel",Person_Job="Adminstrator",Gender="Male"},
            new Person{Id=4,Person_Name="Demet",Person_Job="Manager",Gender="Female"},
            new Person{Id=5,Person_Name="Asli",Person_Job="Business Analyst",Gender="Female"},
        };
        [HttpGet]
        [Route("All")]
        public IEnumerable<Person> Get()
        {
            return persons;
        }

        [HttpGet]
        [Route("Bymsg")]
        public HttpResponseMessage GetAllPersons()
        {
            //creating a response object with both the data and status
            HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.OK, persons);

            //incase we want to send only response and no data
            //  HttpResponseMessage r = new StringContent("Thanks");
            //HttpResponseMessage r = new HttpResponseMessage(HttpStatusCode.NoContent);
            //r.content=null;
            return response;
        }

        //get name by id
        [HttpGet]
        [Route("ById")]
        public IHttpActionResult GetPersonsName_byId(int pid)
        {
            string pname = persons.Where(p => p.Id == pid).SingleOrDefault()?.Person_Name;
            if (pname == null)
            {
                return NotFound();
            }
            return Ok(pname);
        }

        //post 1
        [HttpPost]
        [Route("AllPost")]
        public List<Person> PostAll([FromBody] Person person)
        {
            persons.Add(person);
            return persons;
        }

        //post 2

        [HttpPost]
        [Route("Personp")]
        public IEnumerable<Person> PersonPost([FromUri] int id, string name, string job)
        {
            Person person = new Person();
            person.Id = id;
            person.Person_Name = name;
            person.Person_Job = job;
            persons.Add(person);
            return persons;
        }

        [HttpPut]
        [Route("updperson")]
        public Person Put(int pid, [FromUri] string name, string job, string gender)
        {
            var plist = persons[pid - 1];
            plist.Id = pid;
            plist.Person_Name = name;
            plist.Person_Job = job;
            plist.Gender = gender;
            return plist;
        }

        //delete

        [HttpDelete]
        [Route("delperson")]
        public IEnumerable<Person> Delete(int pid)
        {
            persons.RemoveAt(pid - 1);
            return persons;
        }

        //custom names to web methods
        [HttpGet]
        //[Route("lp")]
        public HttpResponseMessage LoadAllPersons()
        {
            var plist = persons.ToList();
            return Request.CreateResponse(HttpStatusCode.OK, plist);
        }

        [HttpGet]
        //[Route("lmp")]
        public HttpResponseMessage LoadAllMalepersons()
        {
            var plist = persons.Where(p=>p.Gender=="Male").ToList();
            return Request.CreateResponse(HttpStatusCode.OK, plist);
        }
    }


}
