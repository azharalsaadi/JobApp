using JobApp.JobApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobApp.JobApp.Context
{
    internal class JobDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string con = "Server=localhost\\SQLEXPRESS02;Database=comp;Integrated Security=True;TrustServerCertificate=True;";
            optionsBuilder.UseSqlServer(con);
        }

        public DbSet<Company> companies { get; set; }
        public DbSet<Employee> employees { get; set; }


    }
}
