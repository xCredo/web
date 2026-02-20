using Microsoft.EntityFrameworkCore;
using ValeraApi.Models;

namespace ValeraApi.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Valera> Valeras => Set<Valera>();

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
    }
}
