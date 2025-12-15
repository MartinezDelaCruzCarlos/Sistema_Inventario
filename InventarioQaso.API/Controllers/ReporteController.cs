using Microsoft.AspNetCore.Mvc;
using InventarioQaso.Core.Interfaces;
using System.Threading.Tasks;

namespace InventarioQaso.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReporteController : ControllerBase
    {
        private readonly IReporteService _reporteService;

        public ReporteController(IReporteService reporteService)
        {
            _reporteService = reporteService;
        }

        [HttpGet("historial")]
        public async Task<IActionResult> GetMovimientoHistorial()
        {
            try
            {
                var historial = await _reporteService.GetMovimientosReporteAsync();
                return Ok(historial);
            }
            catch (Exception) // CS0168
            {
                return StatusCode(500, "Error interno al obtener el historial.");
            }
        }

        [HttpGet("exportar/csv")]
        public async Task<IActionResult> ExportarMovimientosCSV()
        {
            try
            {
                // CS1501 CORREGIDO: Llamamos al método sin argumentos
                var csvBytes = await _reporteService.GenerarReporteMovimientosCSVAsync(); 
                
                if (csvBytes == null || csvBytes.Length == 0)
                {
                    return NotFound("No se encontraron movimientos para generar el reporte.");
                }

                return File(csvBytes, "text/csv", "ReporteMovimientos.csv");
            }
            catch (Exception) // CS0168
            {
                return StatusCode(500, "Error al generar el archivo CSV.");
            }
        }
    }
}