using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using Custom_Model.Models;
using Custom_Model.CustomBindings;

namespace Custom_Model.CustomBindings
{
    public class CustomBinder:IModelBinder
    {

        public object BindModel(ControllerContext controllerContext,ModelBindingContext bindingContext)
        {
            var request = controllerContext.HttpContext.Request;
            string firstname = request.Form.Get("firstname");
            string middlename = request.Form.Get("middlename");
            string lastname = request.Form.Get("lastname");
            string title = request.Form.Get("title");
            string day = request.Form.Get("day");
            string month = request.Form.Get("month");
            string year = request.Form.Get("year");
            return new CustomModel
            {
                FirstName = firstname,
                MiddleName = middlename,    
                LastName=lastname,
                Title = title,
                Date = day + "/" + month + "/" + year
            };
        }
    }
}