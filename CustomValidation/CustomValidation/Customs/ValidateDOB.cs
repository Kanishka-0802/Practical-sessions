using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace CustomValidation.Customs
{
    public class ValidateDOB : ValidationAttribute
    {


        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            DateTime dob = Convert.ToDateTime(value);

            int age = DateTime.Now.Year - dob.Year;

            if (dob.Month > DateTime.Now.Month ||
               (dob.Month == DateTime.Now.Month && dob.Day > DateTime.Now.Day))
            {
                age--; 
            }

            if (age > 21 && age < 25)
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
