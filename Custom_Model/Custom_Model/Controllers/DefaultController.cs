using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Custom_Model.CustomBindings;
using Custom_Model.Models;

namespace Custom_Model.Controllers
{
    public class DefaultController : Controller
    {
        // GET: Default
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Index([ModelBinder(typeof(CustomBinder))]CustomModel cm)
        {
            ViewBag.fname = cm.FirstName;
            ViewBag.mname = cm.MiddleName;
            ViewBag.lname = cm.LastName;
            ViewBag.ctitle = cm.Title;
            ViewBag.dt = cm.Date;
           

            return View(cm);
        }

        public ActionResult Bundling_Minify()
        {
            return View();
        }
    }
}