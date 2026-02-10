using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace CustomValidation.Customs
{
    public class BirthDateValidation : ValidationAttribute
    {
        protected override ValidationResult  IsValid(object value ,ValidationContext validationContext)
        {
         DateTime birthday = (DateTime)value;
         
        }
    }
}