using Microsoft.EntityFrameworkCore;
using DBconnectivityDEMO.Models; 

namespace DBconnectivityDEMO.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
    }
}