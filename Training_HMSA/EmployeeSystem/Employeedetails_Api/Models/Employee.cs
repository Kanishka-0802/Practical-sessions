namespace Employeedetails_Api.Models
{
    public class Employee
    {
        public int EmpId { get; set; }
        public string EmployeeName { get; set; }
        public string  TowerId{ get; set; }
        public string GradeId {  get; set; }

        public DateTime Dateofjoining { get; set; }
    }
}
