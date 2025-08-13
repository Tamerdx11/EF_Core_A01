using EF_Core_A01.Models;
using Microsoft.EntityFrameworkCore;

namespace EF_Core_A01.Data;

internal class ITIContext : DbContext
{
    public DbSet<Course> Courses { get; set; } // Mapping by Data Annotations []
    public DbSet<Course_Instructor> Course_Instructors { get; set; } // Mapping by Fluent API
    public DbSet<Department> Departments { get; set; } // Mapping by Fluent API
    public DbSet<Instructor> Instructors { get; set; } // Mapping by Data Annotations []
    public DbSet<Stud_Course> Stud_Courses { get; set; } // Mapping by Data Annotations []
    public DbSet<Student> Students { get; set; } // Mapping by Data Annotations []
    public DbSet<Topic> Topics { get; set; } // Mapping by Convention

    override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("server = .; database = ITI; trusted_connection = true; TrustServerCertificate = true");
    }

    override protected void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course_Instructor>(builder =>
        {
            builder.HasKey(x => new { x.Inst_Id, x.Course_Id });

            builder.Property(x => x.Evaluation)
                   .IsRequired(true)
                   .HasMaxLength(100)
                   .HasColumnType("NVarChar");
        });

        modelBuilder.Entity<Department>(builder =>
        {
            builder.HasKey(d => d.Id);

            builder.Property(d => d.Name)
                   .IsRequired(true)
                   .HasMaxLength(30)
                   .HasColumnType("NVarChar");

            builder.Property(d => d.Ins_Id)
                   .IsRequired(true);
                    
        });
    }
}
