using System;

namespace InventarioQaso.Core.Models
{
    // Representa la tabla 'StockCosto' (para optimización del cálculo de inventario)
    public class StockCosto
    {
        public string CodigoProducto { get; set; } // Clave Primaria y Foránea a Producto
        public decimal CostoPromedio { get; set; }
        public decimal StockActual { get; set; }
        public decimal ValorInventario { get; set; } // StockActual * CostoPromedio
        public DateTime UltimaActualizacion { get; set; } = DateTime.Now;
        
        // Propiedad de Navegación
        public Producto Producto { get; set; } 
    }
}