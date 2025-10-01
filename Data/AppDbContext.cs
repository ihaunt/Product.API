using MinhaApi.Api.Models;
using Microsoft.EntityFrameworkCore;


namespace MinhaApi.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        public DbSet<Product> Products => Set<Product>();
    }
}
// configure DbSet 