using System.Collections.Generic;
using System.Threading.Tasks;
using InventarioQaso.Core.Models;
using InventarioQaso.Core.DTOs;

namespace InventarioQaso.Core.Interfaces
{
    public interface IInventarioService
    {
        // 1. Método para registrar productos
        Task<Producto> RegistrarProductoAsync(Producto producto);

        // 2. Método faltante (reportado por usted)
        Task<Movimiento> RegistrarMovimientoAsync(Movimiento movimiento); 

        // 3. Método faltante (reportado por usted)
        Task<decimal> GetStockActualAsync(string codigoProducto);

        // 4. Método faltante (reportado por usted, sustituyendo GetInventarioCompletoAsync)
        Task<IEnumerable<ProductoViewDTO>> ObtenerInventarioCompletoAsync();
    }
}