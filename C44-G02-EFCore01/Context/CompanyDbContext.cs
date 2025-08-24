using C44_G02_EFCore01.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G02_EFCore01.Context
{
    internal class CompanyDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Topic> Topic { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Department> departments { get; set; }
        public DbSet<Course_Ins> course_Ins { get; set; }
        public DbSet<Stud_Course> stud_Courses { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("server =.; database = ITIDb; Trusted_Connection = true; TrustServerCertificate = true ");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department>(builder =>
            {
                builder.ToTable("Department").HasKey(x => x.DId);
                builder.Property(x => x.DId)
                .UseIdentityColumn(10, 10);

                builder.Property(x => x.Name)
                .IsRequired(true)
                .HasColumnType("VarChar")
                .HasMaxLength(20);


                //builder.Property(x => x.HiringDate)
                //.IsRequired(true)
                //.HasDefaultValue("GetDate()");
            }



            );

        }

    }
}
