using Microsoft.EntityFrameworkCore;
using VentasDomain.Entities.Database;

namespace VentasAplication.Data
{
    public class SalesDbContext : DbContext
    {
        public SalesDbContext(DbContextOptions<SalesDbContext> options) : base(options)
        {
        }

        public DbSet<Sale> Sales { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración adicional si es necesaria
            modelBuilder.Entity<Sale>(entity =>
            {
                entity.ToTable("Sales");
                entity.HasKey(e => e.IdVenta);
                
                // Configuración de precisión para decimales
                entity.Property(e => e.PrecioUnitario)
                    .HasPrecision(18, 2);
                
                entity.Property(e => e.DescuentoLinea)
                    .HasPrecision(18, 2);
                
                entity.Property(e => e.TotalLinea)
                    .HasPrecision(18, 2);
            });
        }
    }
}
