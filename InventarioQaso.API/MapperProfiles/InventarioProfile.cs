using AutoMapper;
using InventarioQaso.Core.Models;
using InventarioQaso.API.DTOs; // DTOs de Registro
using InventarioQaso.Core.DTOs; // DTOs de Vista (ProductoViewDTO)

namespace InventarioQaso.API.MapperProfiles
{
    public class InventarioProfile : Profile
    {
        public InventarioProfile()
        {
            // Mapeo de Entrada (API -> Core Model)
            CreateMap<ProductoRegistroDTO, Producto>();

            // Mapeo de Salida (Core DTOs)
            // Se usa para las vistas que combinan información
            CreateMap<ProductoViewDTO, ProductoViewDTO>(); 
            
            // Si tiene un DTO simple, sería:
            // CreateMap<Producto, ProductoDTO>(); 
        }
    }
}