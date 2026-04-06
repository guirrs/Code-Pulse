using Code_Pulse.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace Code_Pulse.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options) { }

        public DbSet<BlogPost> BlogPost {  get; set; }
        public DbSet<Category> Categories { get; set; }
    }
}
