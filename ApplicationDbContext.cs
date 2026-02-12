using Microsoft.EntityFrameworkCore;
using datasoftsunum.Models;

namespace datasoftsunum.Data
{
    public class ApplicationDbContext : DbContext//Ef Core
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
    }
}