using System.Collections.Generic;
using System.Threading.Tasks;
using InventarioQaso.Core.Models;
using InventarioQaso.Core.DTOs;

namespace InventarioQaso.Core.Interfaces
{
    public interface IProductoRepository
    {
        Task<Producto> GetByCodigoAsync(string codigo);
        Task<bool> ExisteCodigoAsync(string codigo);
        Task<Producto> AddAsync(Producto producto);
        Task<Producto> UpdateAsync(Producto producto);
        Task<IEnumerable<Producto>> GetAllAsync();
        
        Task<IEnumerable<ProductoViewDTO>> GetInventarioCompletoConStockAsync();
    }
}