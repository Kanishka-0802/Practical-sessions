using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace CustomValidation.Customs
{
    public class ValidateDateofJoin: ValidationAttribute
    {
    


        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            DateTime doj = Convert.ToDateTime(value);

            if (doj <= DateTime.Now)
            {
                return ValidationResult.Success;
            }
            else
            {
                return new ValidationResult(ErrorMessage);
            }
        }
    }
}
