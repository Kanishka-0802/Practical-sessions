using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Html_Helpers.Models;

namespace Html_Helpers.Controllers
{
    public class StudentController : Controller
    {
        // GET: Student
        public ActionResult Index()
        {
            return View();
        }
        //1.stronglytyped helper

        public ActionResult Strongly_Typed_Helper()
        {
            return View();
        }

        //2.templater helper individual

        public ActionResult TemplateHelper_ind()
        {
            return View();
        }

        //3.templated helper for the entire model

        public ActionResult TemplateForModel()
        {
            return View();
        }


        //4.Display template

        public ActionResult StudentDisplay()
        {
            Student student = new Student()
            {
                RNO = 10,
                Name ="kanishka",
                Address="Coimbatore",
            };
            ViewData["studData"]=student;
            return View(student);
        }

        //5.standard helper

        public ActionResult StandardHelper()
        {

            return View();
        }
    }
}