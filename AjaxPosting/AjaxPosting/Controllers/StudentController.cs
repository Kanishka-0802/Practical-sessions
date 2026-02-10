using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using AjaxPosting.Models;

namespace AjaxPosting.Controllers
{
    public class StudentController : Controller
    {
        StudentContext db = new StudentContext();
        // GET: Student
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public ActionResult CreateStudent(Student student)
        {
            db.Students.Add(student);
            db.SaveChanges();
            string message = "SUCCESS";
            return Json(new {Message=message,JsonRequestBehavior.AllowGet});
        }
        public ActionResult GetStudent(string id)
        {
            List<Student> students = new List<Student>();
            students = db.Students.ToList();
            return Json(students, JsonRequestBehavior.AllowGet);
        }
    }
}