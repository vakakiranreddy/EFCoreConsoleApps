using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HostelMngmt.Models
{
    internal class StudentContext:DbContext
    {
        public DbSet<Student> Students { get; set; }
        public StudentContext() { }
        public StudentContext(DbContextOptions<StudentContext> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            
            optionsBuilder.UseSqlServer("data source=LAPTOP-MFRTOPA7 ;database=HostelMngmtConsole;integrated security=True;trustservercertificate=True;");
        }

    }
}
