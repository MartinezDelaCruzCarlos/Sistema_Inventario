using System.Collections.Generic;
using System.Threading.Tasks;
using InventarioQaso.Core.Interfaces;
using InventarioQaso.Core.Models;
using InventarioQaso.Core.DTOs;

namespace InventarioQaso.Core.Services
{
    // La clase debe implementar la interfaz IInventarioService
    public class InventarioService : IInventarioService
    {
        // Repositorios necesarios para las operaciones de negocio
        private readonly IProductoRepository _productoRepository;
        private readonly IMovimientoRepository _movimientoRepository;
        private readonly IStockCostoRepository _stockCostoRepository;

        // Constructor con Inyección de Dependencias
        public InventarioService(
            IProductoRepository productoRepository,
            IMovimientoRepository movimientoRepository,
            IStockCostoRepository stockCostoRepository)
        {
            _productoRepository = productoRepository;
            _movimientoRepository = movimientoRepository;
            _stockCostoRepository = stockCostoRepository;
        }

        // IMPLEMENTACIÓN 1: Registrar Producto (Necesita inicializar el StockCosto)
        public async Task<Producto> RegistrarProductoAsync(Producto producto)
        {
            var nuevoProducto = await _productoRepository.AddAsync(producto);
            
            // Inicializar StockCosto para el nuevo producto (Stock en 0, Costo en 0)
            await _stockCostoRepository.InicializarStockAsync(nuevoProducto.Codigo); 
            
            return nuevoProducto;
        }

        // IMPLEMENTACIÓN 2: Registrar Movimiento (Requiere recalcular stock/costo)
        public async Task<Movimiento> RegistrarMovimientoAsync(Movimiento movimiento)
        {
            // 1. Guardar el registro de movimiento
            var nuevoMovimiento = await _movimientoRepository.AddAsync(movimiento);
            
            // 2. Recalcular Stock y Costo Promedio (Lógica de inventario valorizado)
            await _stockCostoRepository.RecalcularStockYCostoAsync(movimiento);
            
            return nuevoMovimiento;
        }

        // IMPLEMENTACIÓN 3: Obtener Stock Actual por Código
        public async Task<decimal> GetStockActualAsync(string codigoProducto)
        {
            var stock = await _stockCostoRepository.GetByCodigoAsync(codigoProducto);
            
            // Si no existe el registro de StockCosto (lo cual no debería pasar si se inicializa), devuelve 0.
            return stock?.StockActual ?? 0;
        }

        // IMPLEMENTACIÓN 4: Obtener Inventario Completo (Resuelve el error CS0535)
        public async Task<IEnumerable<ProductoViewDTO>> ObtenerInventarioCompletoAsync()
        {
            // Llama al método del repositorio que realiza el JOIN de Producto y StockCosto
            return await _productoRepository.GetInventarioCompletoConStockAsync();
        }
    }
}