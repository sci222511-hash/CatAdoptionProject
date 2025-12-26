using Microsoft.EntityFrameworkCore; // هذا السطر يحل مشكلة DbContext
using CatAdoptionProject.Models;     // هذا السطر يحل مشكلة كلمة Cat

namespace CatAdoptionProject.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Cat> Cats { get; set; }
    }
}
