using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using CustomValidation.Customs;

namespace CustomValidation.Models
{
    public class JobApplication
    {
        [Required] //attributes 
        [DisplayName("Applicant Name")]
        public string name { get; set; }
        [Display(Name ="Years of Experience")]
        [Range(3,10,ErrorMessage ="Experience must be between  3 and 10 Years")]
        public int experience { get; set; }
        [DisplayName("DOB")]
        [DataType(DataType.Date)]
        [ValidBirthDate(ErrorMessage = "DOB should be between 01/01/1998 and 31/12/2004")]
        
        [ValidateDOB(ErrorMessage = "Age must be >21 and <25 years")]
        [BirthDateValidation]
        public DateTime birthdate { get; set; }
        [Required]
        [Display(Name ="Email ID")]
        [RegularExpression(@"^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})$",
            ErrorMessage = "Invalid Email Format")]

        public string email {  get; set; }
        [GenderValidate(ErrorMessage = "Please select your correct Gender")]
        public string Gender { get; set; }
        [DisplayName("Expected Salary")]
        [RegularExpression(@"^(0(?!\.00) |[1-9]\d{0,6})\.\d{2}$", ErrorMessage ="Salary should be like 60000.45")]
       
        public decimal expsal { get; set; }
        [SkillValidations(ErrorMessage ="Please select 3 or more skills")]
        public List<CheckBox> Skills {  get; set; }
        [Required]
        public string Havepassport { get; set; }

        [ValidateDateofJoin(ErrorMessage = "DOJ must be less than or equal to current date")] 
        public DateTime DateOfJoin { get; set; }

        [ValidatePassword(ErrorMessage = "Password must start with uppercase, followed by a number, then 6 chars.")] 
        public string Password { get; set; }
    }
}