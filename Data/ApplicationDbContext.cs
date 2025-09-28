using Microsoft.EntityFrameworkCore;
using EmployeeManagementWinForms.Models;

namespace EmployeeManagementWinForms.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Employee> Employees { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=NewEmployeeDB;Integrated Security=True;TrustServerCertificate=True;");
        }
    }
}