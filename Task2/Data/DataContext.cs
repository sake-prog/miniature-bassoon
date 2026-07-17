using Microsoft.EntityFrameworkCore;
using Task2.Models;

namespace Task2.Data
{
    public class DataContext :DbContext
    {
        public DataContext(DbContextOptions<DataContext> options)
              : base(options)
        {

        }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<EducationDetail> educationDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Employee>()
                .Property(e => e.Id)
                .HasDefaultValueSql("NEWID()");

            modelBuilder.Entity<EducationDetail>()
                .HasOne(e => e.Employee)
                .WithMany(e => e.EducationDetails)
                .HasForeignKey(e => e.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
