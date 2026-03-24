using Microsoft.EntityFrameworkCore;

namespace Full_CRUD
{
    public class ApplicationDbContextMySql : DbContext
    {
        public ApplicationDbContextMySql(DbContextOptions<ApplicationDbContextMySql> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
        }

        public DbSet<Ejemplo> Ejemplos { get; set; }



    }

}
