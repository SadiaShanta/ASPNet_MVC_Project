using Microsoft.EntityFrameworkCore;
using SadiWeb.Models;

namespace SadiWeb.Data
{
    public class ApplicationDbContext : DbContext //using it accessing entity framework
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        //created categories table & "Category" is the entity class that maps to a database table.
        public DbSet<Category> Categories { get; set; }

        //Adding some data to the category table for example
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Action", DisplayOrder = 1 },
                new Category { Id = 2, Name = "SciFi", DisplayOrder = 2 },
                new Category { Id = 3, Name = "History", DisplayOrder = 3 }
                );
        }
    }
}
