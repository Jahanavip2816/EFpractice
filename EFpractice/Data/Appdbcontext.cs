using EFpractice.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFpractice.Data
{
    public class Appdbcontext : DbContext
    {
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Manager> Managers { get; set; } 
        public string ConnectionString { get; }
        public Appdbcontext()
        {
            ConnectionString = "Data Source=(localdb)\\MSSqlLocalDB;Initial Catalog=EmployeeMngt_EFpractice;Integrated " +
                "Security=True";
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(ConnectionString); 
        }
    }
}
