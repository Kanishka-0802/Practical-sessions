using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace AjaxPosting.Models
{
    public class StudentContext : DbContext
    {
        public StudentContext() : base("name=stdcontext") { }

        public DbSet<Student> Students { get; set; }
    }
}