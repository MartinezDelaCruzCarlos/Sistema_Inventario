using InventarioQaso.Core.Interfaces;
using InventarioQaso.Core.Models;
using InventarioQaso.Data.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace InventarioQaso.Data.Repositories
{
    public class MovimientoRepository : IMovimientoRepository
    {
        private readonly AppDbContext _context;

        public MovimientoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Movimiento> AddAsync(Movimiento movimiento)
        {
            await _context.Movimientos.AddAsync(movimiento);
            await _context.SaveChangesAsync();
            return movimiento;
        }

        // ¡IMPLEMENTACIÓN AGREGADA!
        public async Task<IEnumerable<Movimiento>> GetAllAsync()
        {
            return await _context.Movimientos
                .Include(m => m.Producto) // Cargar la información del producto asociado
                .OrderByDescending(m => m.TimestampRegistro)
                .ToListAsync();
        }
    }
}