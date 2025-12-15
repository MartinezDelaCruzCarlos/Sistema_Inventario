using System.ComponentModel.DataAnnotations;

namespace InventarioQaso.API.DTOs
{
    // Usado para recibir datos del formulario de registro de producto
    public class ProductoRegistroDTO
    {
        [Required(ErrorMessage = "El código es obligatorio.")]
        [StringLength(50, ErrorMessage = "El código no debe exceder los 50 caracteres.")]
        public string Codigo { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(255, ErrorMessage = "El nombre no debe exceder los 255 caracteres.")]
        public string Nombre { get; set; }

        // Opcionales
        public string Unidad { get; set; }
        public string Grupo { get; set; }
        public int StockMinimo { get; set; } = 0;
    }
}