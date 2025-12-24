using AssetManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AssetManagement.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Asset> Assets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Aqui você demonstra que sabe configurar o banco além do padrão
            modelBuilder.Entity<Asset>(builder =>
            {
                builder.HasKey(a => a.Id);
                builder.Property(a => a.Name).IsRequired().HasMaxLength(100);
                builder.Property(a => a.Type).IsRequired().HasMaxLength(50);
                builder.Property(a => a.Value).HasPrecision(18, 2); // Importante para valores monetários
            });
        }
    }
}