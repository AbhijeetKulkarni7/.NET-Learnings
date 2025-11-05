using Microsoft.EntityFrameworkCore;
using System.Data.Common;
using WebAPIDemo.Models.Entities;

namespace WebAPIDemo.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) :  base(options) 
        { 

        
        }

        public DbSet<Employee> Employees { get; set; }
    }
}
