using System.Collections.Generic;
using System.Threading.Tasks;
using InventarioQaso.Core.Models;

namespace InventarioQaso.Core.Interfaces
{
    public interface IReporteService
    {
        Task<IEnumerable<Movimiento>> GetMovimientosReporteAsync();
        
        // La firma que debe implementar:
        Task<byte[]> GenerarReporteMovimientosCSVAsync(); 
    }
}