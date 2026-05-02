using Microsoft.EntityFrameworkCore;
using Tiendita_biker.Models;

namespace Tiendita_biker.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Producto> Productos { get; set; }
        public DbSet<Entrada> Entradas { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<DetalleVenta> DetalleVentas { get; set; }
        public DbSet<Salida> Salidas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Entrada>()
                .HasOne(e => e.Producto)
                .WithMany(p => p.Entradas)
                .HasForeignKey(e => e.ProductoId);

            modelBuilder.Entity<DetalleVenta>()
                .HasOne(d => d.Venta)
                .WithMany(v => v.Detalles)
                .HasForeignKey(d => d.VentaId);

            modelBuilder.Entity<DetalleVenta>()
                .HasOne(d => d.Producto)
                .WithMany(p => p.DetalleVentas)
                .HasForeignKey(d => d.ProductoId);

            modelBuilder.Entity<Salida>()
                .HasOne(s => s.Producto)
                .WithMany(p => p.Salidas)
                .HasForeignKey(s => s.ProductoId);
        }
    }
}