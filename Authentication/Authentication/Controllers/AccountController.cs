using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Authentication.Models;
using Authentication.CustomFilters;

namespace Authentication.Controllers
{
    public class AccountController : Controller
    {
        // GET: Account
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(LoginModel model)
        {
            if (ModelState.IsValid)
            {
                // here we will check the values entered by the user
                if (model.UserName.ToLower()=="admin" && model.Password=="12345")
                {
                    //store the username in a session
                    Session["UserName"] = model.UserName;
                    return RedirectToAction("index", "home");

                }
                else
                {
                    ModelState.AddModelError("", "Invalid user Name or Password");
                    return View(model);
                }
            }
            else
            {
                return View(model);
            }
        }

    }
}