using Microsoft.EntityFrameworkCore;

namespace Full_CRUD
{
    public class ApplicationDbContextSqlServer : DbContext
    {
        public ApplicationDbContextSqlServer(DbContextOptions<ApplicationDbContextSqlServer> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
        }

        public DbSet<Ejemplo> Ejemplos { get; set; }

    }

}
