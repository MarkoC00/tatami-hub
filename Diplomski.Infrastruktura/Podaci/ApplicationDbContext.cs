using Diplomski.Domen.Entiteti;
using Microsoft.EntityFrameworkCore;

namespace Diplomski.Infrastruktura.Podaci
{
    // DbContext - konfiguracija Entity Framework Core i DBSets za entitete
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Studenti { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Ovde se moze dodati konfiguracija entiteta (fluent API)
        }
    }
}