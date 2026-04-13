using Microsoft.EntityFrameworkCore;
using ClassAct1.DTOs.Student;

namespace ClassAct1.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Models.Student> Students { get; set; }
    }
}
