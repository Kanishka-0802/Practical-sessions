using System.Web;
using System.Web.Mvc;

namespace Filter_prj
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
            filters.Add(new Models.LogCustomException());//global level requesting
        }
    }
}
