using System.ComponentModel.DataAnnotations;

namespace Core_EF_CodeFirst.Models
{
    public class Department
    {
        [Key] 
        public int DeptId { get; set; }

        public string? Name { get; set; }

        public List<Employee>? Employees { get; set; }
    }
}
