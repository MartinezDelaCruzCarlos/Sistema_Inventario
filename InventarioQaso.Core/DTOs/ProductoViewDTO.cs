namespace InventarioQaso.Core.DTOs
{
    public class ProductoViewDTO
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Unidad { get; set; }
        public string Grupo { get; set; }
        public int StockMinimo { get; set; }
        public bool Activo { get; set; }
        
        // Datos de StockCosto
        public decimal StockActual { get; set; }
        public decimal CostoPromedio { get; set; }
        public decimal ValorInventario { get; set; }
    }
}