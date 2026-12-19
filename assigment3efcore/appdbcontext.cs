using assigment3efcore.models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace assigment3efcore
{
    internal class appdbcontext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-EH7CR07\\SQLEXPRESS;Database=OnlineLearningPlatformDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
        public DbSet<instractor> instractors { set; get; }
        public DbSet<catogry> catogries { set; get; }
        public DbSet<course> courses { set; get; }

        public DbSet<enrollement> enrollements { set; get; }
        public DbSet<student> students { set; get; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
