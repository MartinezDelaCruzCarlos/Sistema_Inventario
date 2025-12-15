using System;

namespace InventarioQaso.Core.Models
{
    // Representa la tabla 'Productos'
    public class Producto
    {
        public int ProductoID { get; set; } 
        public string Codigo { get; set; } // Campo UNIQUE en SQL
        public string Nombre { get; set; }
        public string Unidad { get; set; }
        public string Grupo { get; set; }
        public int StockMinimo { get; set; }
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public bool Activo { get; set; } = true;
    }
}