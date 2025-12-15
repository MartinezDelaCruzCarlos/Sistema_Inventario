using System;
using System.ComponentModel.DataAnnotations;

namespace InventarioQaso.API.DTOs
{
    // Usado para recibir datos del formulario de movimientos (Ingreso/Salida/Ajuste)
    public class MovimientoRegistroDTO
    {
        [Required(ErrorMessage = "El código de producto es obligatorio.")]
        public string CodigoProducto { get; set; }

        [Required(ErrorMessage = "El tipo de movimiento es obligatorio.")]
        public string TipoMovimiento { get; set; }

        [Range(0.01, 1000000, ErrorMessage = "La cantidad debe ser mayor a cero.")]
        public decimal Cantidad { get; set; }

        // El precio unitario puede ser cero, pero no negativo
        [Range(0, double.MaxValue, ErrorMessage = "El precio unitario no puede ser negativo.")]
        public decimal PrecioUnitario { get; set; } = 0;

        public string Observaciones { get; set; }
        
        public string Usuario { get; set; } // Opcional, puede ser determinado por el sistema
    }
}