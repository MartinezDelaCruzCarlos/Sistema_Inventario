using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QasoSystem; // <--- Asegúrate que coincida con tu namespace

namespace InventarioQaso.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventarioController : ControllerBase
    {
        private readonly AppDbContext _context;

        public InventarioController(AppDbContext context)
        {
            _context = context;
        }

        // 1. OBTENER TODOS LOS PRODUCTOS
        [HttpGet("productos")]
        public async Task<ActionResult<IEnumerable<Producto>>> GetProductos()
        {
            return await _context.Productos.ToListAsync();
        }

        // 2. REGISTRAR UN PRODUCTO NUEVO
        [HttpPost("registrar")]
        public async Task<ActionResult> RegistrarProducto(Producto producto)
        {
            if (await _context.Productos.AnyAsync(p => p.Codigo == producto.Codigo))
            {
                return BadRequest("El código de producto ya existe.");
            }

            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();
            return Ok(producto);
        }

        // 3. REGISTRAR UN MOVIMIENTO (ENTRADA/SALIDA)
        [HttpPost("movimiento")]
        public async Task<ActionResult> RegistrarMovimiento(Movimiento mov)
        {
            var producto = await _context.Productos.FirstOrDefaultAsync(p => p.Codigo == mov.CodigoProducto);

            if (producto == null) return NotFound("Producto no encontrado.");

            // Lógica de inventario
            if (mov.Tipo == "INGRESO")
            {
                // Calcular nuevo costo promedio ponderado
                decimal valorTotalActual = producto.StockActual * producto.CostoPromedio;
                decimal valorIngreso = mov.Cantidad * (mov.Total / mov.Cantidad); // Precio unitario implícito
                // Nota: Asumiendo que 'mov.Total' viene del frontend como Cantidad * PrecioUnitario
                
                // Si es el primer ingreso, el costo promedio es el precio de este ingreso
                if (producto.StockActual == 0) 
                {
                     producto.CostoPromedio = mov.Total / mov.Cantidad;
                }
                else 
                {
                    // Fórmula de promedio ponderado
                    producto.CostoPromedio = (valorTotalActual + mov.Total) / (producto.StockActual + mov.Cantidad);
                }

                producto.StockActual += mov.Cantidad;
            }
            else if (mov.Tipo == "SALIDA")
            {
                if (producto.StockActual < mov.Cantidad) return BadRequest("Stock insuficiente.");
                producto.StockActual -= mov.Cantidad;
            }

            // Guardar cambios
            _context.Movimientos.Add(mov);
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Movimiento registrado", nuevoStock = producto.StockActual });
        }
    }
}