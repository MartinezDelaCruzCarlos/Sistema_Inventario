using InventarioQaso.API.DTOs;
using InventarioQaso.Core.Interfaces;
using InventarioQaso.Core.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using AutoMapper;

[Route("api/[controller]")]
[ApiController]
public class MovimientoController : ControllerBase
{
    private readonly IInventarioService _inventarioService;
    private readonly IMapper _mapper;

    public MovimientoController(IInventarioService inventarioService, IMapper mapper)
    {
        _inventarioService = inventarioService;
        _mapper = mapper;
    }

    /// <summary>
    /// POST /api/Movimiento - Registra una transacción de inventario.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> RegistrarMovimiento([FromBody] MovimientoRegistroDTO movimientoDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            // Mapeo DTO -> Modelo de Dominio
            var movimiento = _mapper.Map<Movimiento>(movimientoDto);
            
            // Asignación de valores de sistema
            movimiento.FechaMovimiento = DateTime.Today; 
            movimiento.Usuario = movimiento.Usuario ?? "WEB_APP"; // Usuario por defecto si no se especifica

            // Llamada al Core Service (Lógica de costeo y stock)
            var nuevoMovimiento = await _inventarioService.RegistrarMovimientoAsync(movimiento);

            return StatusCode(201, new { 
                Mensaje = $"Movimiento de {nuevoMovimiento.TipoMovimiento} registrado.", 
                NuevoStock = nuevoMovimiento.StockResultante 
            });
        }
        catch (InvalidOperationException ex)
        {
            // Captura errores de stock insuficiente o producto inexistente
            return BadRequest(new { Error = "Validación de Inventario", Mensaje = ex.Message });
        }
        catch (ArgumentException ex)
        {
            // Captura errores de tipo de movimiento inválido
            return BadRequest(new { Error = "Datos Inválidos", Mensaje = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Error = "Error Interno", Mensaje = "Error al procesar el movimiento: " + ex.Message });
        }
    }
}