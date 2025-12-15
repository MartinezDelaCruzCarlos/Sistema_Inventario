using System.Collections.Generic;
using System.Threading.Tasks;
using InventarioQaso.Core.Interfaces;
using InventarioQaso.Core.Models;

namespace InventarioQaso.Core.Services
{
    public class ReporteService : IReporteService // <- Debe implementar la interfaz
    {
        private readonly IMovimientoRepository _movimientoRepository;
        
        public ReporteService(IMovimientoRepository movimientoRepository)
        {
            _movimientoRepository = movimientoRepository;
        }

        // Método que ya teníamos
        public async Task<IEnumerable<Movimiento>> GetMovimientosReporteAsync()
        {
            return await _movimientoRepository.GetAllAsync();
        }

        // ¡VERIFICAR QUE ESTA IMPLEMENTACIÓN SEA EXACTA!
        public async Task<byte[]> GenerarReporteMovimientosCSVAsync()
        {
            var movimientos = await _movimientoRepository.GetAllAsync();
            
            // --- Lógica de Generación CSV ---
            var csvContent = "CodigoProducto,TipoMovimiento,Cantidad\n";
            foreach (var mov in movimientos)
            {
                // Asumiendo que CodigoProducto, TipoMovimiento y Cantidad existen en el modelo Movimiento
                csvContent += $"{mov.CodigoProducto},{mov.TipoMovimiento},{mov.Cantidad}\n";
            }
            
            return System.Text.Encoding.UTF8.GetBytes(csvContent);
        }
    }
}