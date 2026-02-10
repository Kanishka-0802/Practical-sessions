using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Web_API.Models;

namespace Web_API.Controllers
{
    public class EmployeeController : ApiController
    {
        static List<Employee> employees = new List<Employee>() {
            new Employee{Id=1,Employee_Name="Kanishka",Employee_Job="Developer",Department="IT",Gender="Male"},
            new Employee{Id=2,Employee_Name="Chandran",Employee_Job="HR Manager",Department="HR",Gender="Male"},
            new Employee{Id=3,Employee_Name="Divya",Employee_Job="Analyst",Department="Finance",Gender="Female"},
            new Employee{Id=4,Employee_Name="Indhu",Employee_Job="Team Lead",Department="IT",Gender="Female"},
            new Employee{Id=5,Employee_Name="Kathir",Employee_Job="Designer",Department="Marketing",Gender="Male"},
        };

        
        [HttpGet]
        [Route("api/employee/all")]
        public IEnumerable<Employee> Get()
        {
            return employees;
        }

        
        [HttpGet]
        [Route("api/employee/byid")]
        public IHttpActionResult GetEmployeeById(int id)
        {
            var emp = employees.SingleOrDefault(e => e.Id == id);
            if (emp == null)
                return NotFound();
            return Ok(emp);
        }

      
        [HttpPost]
        [Route("api/employee/add")]
        public IEnumerable<Employee> Post([FromBody] Employee employee)
        {
            employees.Add(employee);
            return employees;
        }

       
        [HttpPut]
        [Route("api/employee/update")]
        public IHttpActionResult Put(int id, [FromUri] string name, string job, string dept, string gender)
        {
            var emp = employees.SingleOrDefault(e => e.Id == id);
            if (emp == null)
                return NotFound();

            emp.Employee_Name = name;
            emp.Employee_Job = job;
            emp.Department = dept;
            emp.Gender = gender;

            return Ok(emp);
        }

       
        [HttpDelete]
        [Route("api/employee/delete")]
        public IEnumerable<Employee> Delete(int id)
        {
            var emp = employees.SingleOrDefault(e => e.Id == id);
            if (emp != null)
                employees.Remove(emp);

            return employees;
        }
    }
}
