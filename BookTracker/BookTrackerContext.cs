using Microsoft.EntityFrameworkCore;
using BookTracker.Models;

namespace BookTracker.Data
{
    public class BookTrackerContext : DbContext
    {
        public DbSet<Ksiazka> Ksiazki { get; set; }
        public DbSet<Wypozyczenie> Wypozyczenia { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // connection string
            optionsBuilder.UseSqlServer(@"Server=(LocalDb)\MSSQLLocalDB;Database=BookTracker;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}