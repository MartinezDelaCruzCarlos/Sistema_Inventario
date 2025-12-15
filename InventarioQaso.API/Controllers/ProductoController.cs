using Microsoft.AspNetCore.Mvc;
using InventarioQaso.Core.Interfaces;
using InventarioQaso.Core.Models;
using InventarioQaso.API.DTOs; // Usamos DTOs de registro (entrada)
using InventarioQaso.Core.DTOs; // Usamos DTOs de vista (salida)
using AutoMapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace InventarioQaso.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductoController : ControllerBase
    {
        private readonly IInventarioService _inventarioService;
        private readonly IMapper _mapper;

        public ProductoController(IInventarioService inventarioService, IMapper mapper)
        {
            _inventarioService = inventarioService;
            _mapper = mapper;
        }

        [HttpPost]
        public async Task<IActionResult> RegistrarProducto([FromBody] ProductoRegistroDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                // Mapea el DTO de entrada al Modelo de Core
                var producto = _mapper.Map<Producto>(dto);
                var nuevoProducto = await _inventarioService.RegistrarProductoAsync(producto);
                
                // Devuelve 201 CreatedAtAction, referenciando el método GetInventarioCompleto
                return CreatedAtAction(nameof(GetInventarioCompleto), new { codigo = nuevoProducto.Codigo }, nuevoProducto);
            }
            catch (Exception)
            {
                // Registro de errores omitido por simplicidad
                return StatusCode(500, "Error interno al registrar el producto.");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetInventarioCompleto()
        {
            try
            {
                // ¡CORRECCIÓN APLICADA! Usando ObtenerInventarioCompletoAsync()
                IEnumerable<ProductoViewDTO> inventario = await _inventarioService.ObtenerInventarioCompletoAsync();
                return Ok(inventario);
            }
            catch (Exception)
            {
                // Registro de errores omitido por simplicidad
                return StatusCode(500, "Error interno al obtener el inventario.");
            }
        }
        
        // Aquí irían otros métodos como [HttpPut] y [HttpDelete]
    }
}