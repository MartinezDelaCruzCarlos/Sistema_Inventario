using InventarioQaso.Core.Interfaces;
using InventarioQaso.Core.Models;
using InventarioQaso.Data.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InventarioQaso.Core.DTOs;

namespace InventarioQaso.Data.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly AppDbContext _context;

        public ProductoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Producto> GetByCodigoAsync(string codigo)
        {
            return await _context.Productos
                .FirstOrDefaultAsync(p => p.Codigo == codigo);
        }

        public async Task<bool> ExisteCodigoAsync(string codigo)
        {
            return await _context.Productos.AnyAsync(p => p.Codigo == codigo);
        }

        public async Task<Producto> AddAsync(Producto producto)
        {
            await _context.Productos.AddAsync(producto);
            await _context.SaveChangesAsync();
            return producto;
        }

        public async Task<IEnumerable<Producto>> GetAllAsync()
        {
            return await _context.Productos
                .OrderBy(p => p.Codigo)
                .ToListAsync();
        }

        public async Task<Producto> UpdateAsync(Producto producto)
        {
            _context.Productos.Update(producto);
            await _context.SaveChangesAsync();
            return producto;
        }
        
        public async Task<IEnumerable<ProductoViewDTO>> GetInventarioCompletoConStockAsync()
        {
            var inventario = await (
                from producto in _context.Productos
                join stockCosto in _context.StockCosto
                    on producto.Codigo equals stockCosto.CodigoProducto into stockGroup
                from stock in stockGroup.DefaultIfEmpty()
                where producto.Activo == true
                orderby producto.Nombre
                select new ProductoViewDTO
                {
                    Codigo = producto.Codigo,
                    Nombre = producto.Nombre,
                    Unidad = producto.Unidad,
                    Grupo = producto.Grupo,
                    StockMinimo = producto.StockMinimo,
                    Activo = producto.Activo,
                    StockActual = stock != null ? stock.StockActual : 0,
                    CostoPromedio = stock != null ? stock.CostoPromedio : 0,
                    ValorInventario = stock != null ? stock.ValorInventario : 0
                }
            ).ToListAsync();

            return inventario;
        }
    }
}