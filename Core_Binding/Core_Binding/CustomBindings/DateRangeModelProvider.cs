using Microsoft.AspNetCore.Mvc.ModelBinding;
using Core_Binding.Models;
namespace Core_Binding.CustomBindings
{
    public class DateRangeModelProvider : IModelBinderProvider
    {
        public IModelBinder? GetBinder(ModelBinderProviderContext context)
        {
            //based om model type meta data.this method  will decide to ca;; either the 


            if (context.Metadata.ModelType == typeof(DateRange))
            {
                return new DateRangeModelBinder();
            }
            return null;
        }
    }
}
