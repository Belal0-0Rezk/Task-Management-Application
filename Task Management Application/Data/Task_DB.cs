using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task_Management_Application.Models;

namespace Task_Management_Application.Data
{
    class Task_DB : DbContext
    {
        public Task_DB() {}

        public Task_DB(DbContextOptions options) : base(options) { }

        public virtual DbSet<User> User { get; set; }
        public virtual DbSet<Tasks> Tasks { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=DESKTOP-K5NGEGR;Initial Catalog=TaskDB;Integrated Security=True;Trust Server Certificate=True");
        }
    }
}
