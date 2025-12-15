using InventarioQaso.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace InventarioQaso.Data.Context
{
    public class AppDbContext : DbContext
    {
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Movimiento> Movimientos { get; set; }
        public DbSet<StockCosto> StockCosto { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Producto>()
                .HasIndex(p => p.Codigo)
                .IsUnique();
            
            modelBuilder.Entity<Producto>()
                .Property(p => p.Codigo)
                .HasMaxLength(50);

            modelBuilder.Entity<Movimiento>()
                .HasOne(m => m.Producto) 
                .WithMany()
                .HasForeignKey(m => m.CodigoProducto)
                .HasPrincipalKey(p => p.Codigo)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Movimiento>()
                .Property(m => m.Cantidad)
                .HasColumnType("decimal(18, 2)");
            
            modelBuilder.Entity<Movimiento>()
                .Property(m => m.PrecioUnitario)
                .HasColumnType("decimal(18, 4)");
            
            modelBuilder.Entity<Movimiento>()
                .Property(m => m.ValorTotal)
                .HasColumnType("decimal(18, 2)");

            modelBuilder.Entity<StockCosto>()
                .HasKey(s => s.CodigoProducto);
                
            modelBuilder.Entity<StockCosto>()
                .Property(s => s.CostoPromedio)
                .HasColumnType("decimal(18, 4)");
                
            modelBuilder.Entity<StockCosto>()
                .HasOne(s => s.Producto)
                .WithOne()
                .HasForeignKey<StockCosto>(s => s.CodigoProducto)
                .HasPrincipalKey<Producto>(p => p.Codigo)
                .OnDelete(DeleteBehavior.Cascade);

            // Configurar la precisión para todas las propiedades de tipo decimal
    foreach (var property in modelBuilder.Model.GetEntityTypes()
        .SelectMany(t => t.GetProperties())
        .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
    {
        // Asignar Precision (ej. 18 dígitos en total) y Scale (ej. 4 decimales)
        property.SetPrecision(18);
        property.SetScale(4);
    }
        }
    }
}