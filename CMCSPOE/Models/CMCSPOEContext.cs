using System.Collections.Generic;
using System.Configuration; // Add reference to System.Configuration for connection string
using Microsoft.EntityFrameworkCore;

namespace CMCSPOE.Models
{
    public class CMCSPOEContext : DbContext
    {
        // This DbSet represents the Claims table in the database
        public DbSet<Claim> Claims { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Configure EF Core to use SQLite and specify the connection string.
            // This will create a local file named 'cmcspoe.db' in the application directory.
            optionsBuilder.UseSqlite("Data Source=cmcspoe.db");

            // Enable lazy loading (requires Microsoft.EntityFrameworkCore.Proxies)
            optionsBuilder.UseLazyLoadingProxies();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Ensure the primary key is correctly set (Id is already defined in Claim.cs)
            modelBuilder.Entity<Claim>().HasKey(c => c.Id);

            // Note: Since you use TotalAmount => HoursWorked * HourlyRate, 
            // EF Core will not map TotalAmount to the database as it's a computed property.
        }
    }
}