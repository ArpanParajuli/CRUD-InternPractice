using Microsoft.EntityFrameworkCore;
using server.Models;


namespace server.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        

        public DbSet<Student> Students { get; set; }
    }
}