using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Filter_prj.CustomFilters;
namespace Filter_prj.Controllers
{
    public class CustomController : Controller
    {
        // GET: Custom
        public string Index()
        {
            return "Index Action of CUstom Controller Invoked";
        }
        [TrackExecutions]
        public string Welcome()
        {
            throw new Exception("Exception Occurred ");

        }
    }
}