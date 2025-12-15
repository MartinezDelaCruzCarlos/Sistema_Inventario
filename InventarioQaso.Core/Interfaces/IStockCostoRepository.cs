using System.Threading.Tasks;
using InventarioQaso.Core.Models;

namespace InventarioQaso.Core.Interfaces
{
    public interface IStockCostoRepository
    {
        // Obtener el registro actual de StockCosto
        Task<StockCosto> GetByCodigoAsync(string codigoProducto);
        
        // El método de inicialización que está implementado en el repositorio
        Task InicializarStockAsync(string codigoProducto);

        // El método de cálculo que está implementado en el repositorio
        Task RecalcularStockYCostoAsync(Movimiento movimiento);
    }
}