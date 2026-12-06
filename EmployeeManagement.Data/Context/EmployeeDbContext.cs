using EmployeeManagement.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Data.Context
{
    // Represents the database context for employee management.
    public class EmployeeDbContext : DbContext
    {
        // Constructor that accepts DbContext options.
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : base(options)
        {
        }

        // DbSet representing the Employees table in the database.
        public DbSet<Employee> Employees { get; set; }
    }
}