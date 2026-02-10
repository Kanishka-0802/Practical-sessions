using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace Fluent_API.Models
{
    public class EBContext: DbContext
    {
        public EBContext():base("name=edmodel") {
        }
        public DbSet<Employee> Employees { get; set; }

        public DbSet<Department> Departments { get; set; }

    }
}