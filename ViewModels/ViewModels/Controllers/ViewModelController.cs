using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ViewModels.Models;

namespace ViewModels.Controllers
{
    public class ViewModelController : Controller
    {
        // GET: ViewModel
        public ActionResult Index()
        {
            return View();
        }
        //1. Accessing viewmodel

        public ActionResult Employee_FullDetails()
        {
            Employee emp = new Employee()
            {
                Eid = 1001,
                Ename = "Sastika",
                Salary = 90000,
                AddressId= 1,
            };
            Address addr = new Address()
            {
                AddressId = 1001,
                DoorNo = "4,ABC villa",
                Street = "Gulli No.420",
                City = "Dream City"
            };

            //create a view model object

            EmployeeAddress employeeAddress = new EmployeeAddress()
            {
                employee = emp,
                address = addr,
                PageTitle="Employee Details"
            };

            return View(employeeAddress);
        }
    }
}