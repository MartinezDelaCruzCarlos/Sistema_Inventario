using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema; // <--- NECESARIO PARA CORREGIR EL DECIMAL

namespace QasoSystem 
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Producto> Productos { get; set; }
        public DbSet<Movimiento> Movimientos { get; set; }
    }

    public class Producto
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Unidad { get; set; }
        public string Grupo { get; set; }
        public int StockMin { get; set; }

        // CORRECCIÓN: Definimos que son decimales con 2 dígitos (ej: 150.50)
        [Column(TypeName = "decimal(18, 2)")] 
        public decimal StockActual { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal CostoPromedio { get; set; }
    }

    public class Movimiento
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string CodigoProducto { get; set; }
        public string Tipo { get; set; } 
        
        // CORRECCIÓN: Definimos decimales aquí también
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Cantidad { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal Total { get; set; }
    }
}