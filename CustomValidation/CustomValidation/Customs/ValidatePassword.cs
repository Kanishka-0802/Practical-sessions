using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace CustomValidation.Customs
{
    public class ValidatePassword:ValidationAttribute
    {
   
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            string password = Convert.ToString(value);

         
            if (Regex.IsMatch(password, @"^[A-Z][0-9].{6}$"))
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
