using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Web;
using System.IO;

namespace Filter_prj.Models
{
    public class LogCustomException : FilterAttribute, IExceptionFilter
    {
        public void OnException(ExceptionContext filtercontext)
        {
            if (!filtercontext.ExceptionHandled)
            {
                var exceptionmessage = filtercontext.Exception.Message;
                var stacktrace = filtercontext.Exception.StackTrace;
                var controllername = filtercontext.RouteData.Values["controller"].ToString();
                var actionname = filtercontext.RouteData.Values["action"].ToString();
                string msg = "Date : "+DateTime.Now.ToString()+" Controller Name : " +
                    controllername + "Action Name : "+actionname + " Error Message : "+
                    exceptionmessage + Environment.NewLine + "Stack Trace : "+ stacktrace;

                File.AppendAllText(HttpContext.Current.Server.MapPath("~/ErrorLog/Log.txt"),msg);
                filtercontext.ExceptionHandled = true;
                filtercontext.Result = new ViewResult()
                {
                    ViewName = "Error"
                };
            }
        }
    }
}