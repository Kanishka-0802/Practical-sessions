using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Html_Helpers.CustomHelpers
{
    public  static class CustomExtensionHelpers
    {

        public static IHtmlString RedLabel(this HtmlHelper html_obj,string content)
        {
            string str = String.Format("<label><i><font color=red>{0}</font></i></label>", content);

            return new HtmlString(str);
        }

        public static IHtmlString BlueLabel(this HtmlHelper html_obj, string content)
        {
            string str = String.Format("<label><i><font color=Blue>{0}</font></i></label>", content);

            return new HtmlString(str);
        }
    }
}