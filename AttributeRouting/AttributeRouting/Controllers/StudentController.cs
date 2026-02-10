using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using AttributeRouting.Models;

namespace AttributeRouting.Controllers
{

    [RoutePrefix("Trainees")]

    public class StudentController : Controller
    {
        // GET: Student

        List<Student> students = new List<Student>()
        {

              new Student{Id=1,Name="Virat"},
              new Student{Id=2,Name="Rajat"},
              new Student{Id=3,Name="Buvi"},
              new Student{Id=4,Name="Jithesh"},
              new Student{Id=5,Name="Phil salt"},
        };
        [Route("")]
        public ActionResult Index()
        {
            return View();
        }
        [HttpGet]
        [Route]
        public ActionResult GetAllStudents()
        {
            return View(students);
        }
        [HttpGet]
        //[Route("{studentid:int}")]

        [Route("{studentid:int:min(3)}")]
        [Route("{studentId:int:range(1,3)}")]

        public ActionResult GetStudentDetails(int studentid)
        {
            Student stud = students.FirstOrDefault(s => s.Id == studentid);
            ViewBag.data="Student Id";
            return View(stud);
        }

        [HttpGet]
        [Route("{studentname:alpha}")]
        public ActionResult GetStudentDetails(string studentname)
        {
            Student stud = students.FirstOrDefault(s => s.Name == studentname);
            //ViewBag.data="Student Name";
            return View(stud);
        }

        //get studentcourses
        [HttpGet]
        [Route("{studentid:int}/courses")]
        public ActionResult GetStudentCourses(int studentid)
        {
            List<string> Courselist;
            if (studentid == 1)
            {
                Courselist = new List<string>() { "Asp.Net", "C#", "SQL" };

            }
            else if (studentid == 2)
            {
                Courselist = new List<string>() { "MVC", "C#", "SQL" };
            }
            else if(studentid == 3)
            {
                Courselist = new List<string>() { "Asp.Net", "Javascript", "WebAPI" };
            }
            else
            {
                Courselist = new List<string>() { "Boostrap", "JQuery", "ReactJS" };
            }
            ViewBag.courses=Courselist;
            return View();
        }


        //populate the second object model trainer
        //~ is used to override a routeprefix
        [Route("~/Technical/trainers")]

        public ActionResult GetTrainers()
        {
            List<Trainer> trainers = new List<Trainer>()
            {
                new Trainer { Id = 100, Name = "Geetha" },
                new Trainer { Id = 101, Name = "Anand" },
                new Trainer { Id = 102, Name = "Jamuna" }
            };
            return View(trainers);
        }
    }
}