using Microsoft.EntityFrameworkCore;
using datasoftsunum.Models.Entity;

namespace datasoftsunum.Data
{   //uygulama ile db arasinda baglanti sagliyor
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
    }
}