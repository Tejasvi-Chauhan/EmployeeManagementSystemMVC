using Microsoft.EntityFrameworkCore;
using EmployeeManagementSystemMVC.Models;

namespace EmployeeManagementSystemMVC.Data

{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }

    }
}
