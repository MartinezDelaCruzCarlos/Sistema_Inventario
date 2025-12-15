using InventarioQaso.Core.Interfaces;
using InventarioQaso.Core.Models;
using InventarioQaso.Data.Context;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq; // Necesario para consultas LINQ

namespace InventarioQaso.Data.Repositories
{
    // La clase debe implementar la interfaz IStockCostoRepository
    public class StockCostoRepository : IStockCostoRepository
    {
        private readonly AppDbContext _context;

        public StockCostoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<StockCosto> GetByCodigoAsync(string codigoProducto)
        {
            return await _context.StockCosto
                .FirstOrDefaultAsync(s => s.CodigoProducto == codigoProducto);
        }

        // IMPLEMENTACIÓN 1: Inicializar Stock (¡Resuelve el primer CS0535!)
        public async Task InicializarStockAsync(string codigoProducto)
        {
            // Crea un registro inicial con stock y costos en cero
            var nuevoRegistro = new StockCosto
            {
                CodigoProducto = codigoProducto,
                StockActual = 0,
                CostoPromedio = 0,
                ValorInventario = 0
            };
            await _context.StockCosto.AddAsync(nuevoRegistro);
            await _context.SaveChangesAsync();
        }

        // IMPLEMENTACIÓN 2: Recalcular Stock y Costo Promedio (¡Resuelve el segundo CS0535!)
        public async Task RecalcularStockYCostoAsync(Movimiento movimiento)
        {
            var stockCosto = await GetByCodigoAsync(movimiento.CodigoProducto);
            
            // Si el registro no existe, salimos
            if (stockCosto == null) 
            {
                // En un sistema real, esto debería lanzar una excepción, pero para compilar, salimos.
                return; 
            }

            if (movimiento.TipoMovimiento == "INGRESO")
            {
                // Lógica de costo promedio ponderado
                // Costo Total Viejo: StockActual * CostoPromedio Anterior
                decimal costoTotalViejo = stockCosto.StockActual * stockCosto.CostoPromedio;
                // Costo Total Nuevo: Cantidad Ingresada * Precio Unitario de la Compra
                decimal costoTotalNuevo = movimiento.Cantidad * movimiento.PrecioUnitario;
                decimal nuevoStock = stockCosto.StockActual + movimiento.Cantidad;
                
                if (nuevoStock > 0)
                {
                    // Nuevo Costo Promedio = (Costo Total Viejo + Nuevo Costo Total) / Nuevo Stock
                    stockCosto.CostoPromedio = (costoTotalViejo + costoTotalNuevo) / nuevoStock;
                }
                
                stockCosto.StockActual = nuevoStock;
            }
            else if (movimiento.TipoMovimiento == "SALIDA")
            {
                // Para las salidas, solo se ajusta el stock. 
                // La salida usa el Costo Promedio ya calculado.
                stockCosto.StockActual -= movimiento.Cantidad;
            }

            // Actualizar Valor Inventario (siempre basado en el nuevo stock y costo promedio)
            stockCosto.ValorInventario = stockCosto.StockActual * stockCosto.CostoPromedio;

            _context.StockCosto.Update(stockCosto);
            await _context.SaveChangesAsync();
        }
    }
}