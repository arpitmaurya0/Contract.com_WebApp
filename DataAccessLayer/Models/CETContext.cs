using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Models
{
    public class CETContext : DbContext
    {
        public CETContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Employee_Details> EmployeeDetails { get; set; }
        public DbSet<User_Details> UserDetails { get; set; }
    }
}
