using System.Collections.Generic;
using System.Threading.Tasks;
using InventarioQaso.Core.Models;

namespace InventarioQaso.Core.Interfaces
{
    public interface IMovimientoRepository
    {
        // Métodos de registro de movimientos (ej. AddAsync)
        Task<Movimiento> AddAsync(Movimiento movimiento);
        
        // ¡AGREGAR ESTA LÍNEA!
        // El ReporteService la necesita para obtener el historial completo
        Task<IEnumerable<Movimiento>> GetAllAsync(); 

        // Puede haber otros métodos (ej. GetByCodigoProductoAsync)
    }
}