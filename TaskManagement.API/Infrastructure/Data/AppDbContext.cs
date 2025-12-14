
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using TaskManagement.API.Domain.Entities;
using TaskManagement.API.Domain.Enums;

namespace TaskManagement.API.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Team> Teams { get; set; }
        public DbSet<TaskItem> Tasks { get; set; }
        public DbSet<Notification> Notifications { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<User>().HasData(
    new User
    {
        Id = 1,
        FullName = "Admin User",
        Email = "admin@demo.com",
        Role = UserRole.Admin,
        Password = "Admin123!"
    },
    new User
    {
        Id = 2,
        FullName = "Manager User",
        Email = "manager@demo.com",
        Role = UserRole.Manager,
        Password = "Manager123!"
    },
    new User
    {
        Id = 3,
        FullName = "Employee User",
        Email = "employee@demo.com",
        Role = UserRole.Employee,
        Password = "Employee123!"
    }
);

        }



    }
}
