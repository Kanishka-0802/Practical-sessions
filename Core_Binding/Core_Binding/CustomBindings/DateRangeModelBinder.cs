using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Globalization;
using Core_Binding.Models;
using System.Threading.Tasks;

namespace Core_Binding.CustomBindings
{
    public class DateRangeModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            CultureInfo provider = CultureInfo.InvariantCulture;

            //get the query string parameter
            var query = bindingContext.HttpContext.Request.Query;
            //fetch the values based on the key
            var datarangequerystring = query["range"].ToString();

            //check if the value is null or empty
            if (string.IsNullOrEmpty(datarangequerystring))
            {
                return Task.CompletedTask;
            }

            var datevalues = datarangequerystring.Split('-');

            if (datevalues.Length != 2)
            {
                bindingContext.ModelState.AddModelError(bindingContext.ModelName, "Invalid Date Range format.");
                return Task.CompletedTask;
            }

            if (DateTime.TryParseExact(datevalues[0], "MM/dd/yyyy", provider, DateTimeStyles.None, out DateTime startdate) &&
                DateTime.TryParseExact(datevalues[1], "MM/dd/yyyy", provider, DateTimeStyles.None, out DateTime enddate))
            {
                var dateRange = new DateRange { StartDate = startdate, EndDate = enddate };
                bindingContext.Result = ModelBindingResult.Success(dateRange);
            }
            else
            {
                bindingContext.ModelState.AddModelError(bindingContext.ModelName, "Invalid date format. Use MM/dd/yyyy.");
            }

            return Task.CompletedTask;
        }
    }

   
}
