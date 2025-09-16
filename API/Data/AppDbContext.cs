using API.Entities;
using Microsoft.EntityFrameworkCore;

namespace API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {

        }

        // Define DbSet<TEntity> properties here for your entities
        public DbSet<AppUser> Users { get; set; }
    }
}