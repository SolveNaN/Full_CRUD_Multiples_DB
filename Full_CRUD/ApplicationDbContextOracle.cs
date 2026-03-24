using Microsoft.EntityFrameworkCore;

namespace Full_CRUD
{
    public class ApplicationDbContextOracle : DbContext
    {
        public ApplicationDbContextOracle(DbContextOptions<ApplicationDbContextOracle> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
        }

        public DbSet<Ejemplo> EJEMPLOS { get; set; }

    }

}
