using System;
using System.Data.Entity;
using System.Linq;

namespace CodeFirstDemo
{
    public class Model1 : DbContext
    {

        public virtual DbSet<Ipl> IPLs { get; set; }

        public virtual DbSet<Student> Students { get; set; }



    }
    }