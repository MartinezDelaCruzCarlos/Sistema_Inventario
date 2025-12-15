using System;

namespace InventarioQaso.Core.Models
{
    // Representa la tabla 'Movimientos'
    public class Movimiento
    {
        public int MovimientoID { get; set; }
        public string CodigoProducto { get; set; } // Clave Foránea a Producto
        public DateTime FechaMovimiento { get; set; }
        public string TipoMovimiento { get; set; } // INGRESO, SALIDA, AJUSTE_POSITIVO, etc.
        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal ValorTotal { get; set; } // Cantidad * PrecioUnitario (o Costo Promedio en salidas)
        public string Usuario { get; set; }
        public DateTime TimestampRegistro { get; set; } = DateTime.Now;
        public string Observaciones { get; set; }
        public decimal StockResultante { get; set; } // Almacena el stock después de este movimiento
        
        // Propiedad de Navegación de Entity Framework Core
        public Producto Producto { get; set; } 
    }
}