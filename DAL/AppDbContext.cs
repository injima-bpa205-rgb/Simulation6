using Microsoft.EntityFrameworkCore;
using WebApplication8.Models;

namespace WebApplication8.DAL
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Member> Members { get; set; }
        public DbSet<Position>Positions { get; set; }
    }
}
