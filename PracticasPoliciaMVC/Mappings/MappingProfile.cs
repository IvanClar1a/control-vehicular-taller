using AutoMapper;
using PracticasPoliciaMVC.DTOs;
using PracticasPoliciaMVC.Models;

namespace PracticasPoliciaMVC.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Vehiculo, VehiculoDto>()
            .ForMember(dest => dest.CantidadIngresosTaller,
                opt => opt.MapFrom(src => src.OrdenesTaller.Count));

        CreateMap<VehiculoDto, Vehiculo>()
            .ForMember(dest => dest.OrdenesTaller, opt => opt.Ignore());
        
        CreateMap<Repuesto, RepuestoDto>().ReverseMap();
        CreateMap<OrdenTaller, OrdenTallerDto>()
            .ForMember(dest => dest.VehiculoInfo,
                opt => opt.MapFrom(src => src.Vehiculo != null
                    ? $"{src.Vehiculo.Patente} - {src.Vehiculo.Marca} {src.Vehiculo.Modelo}"
                    : string.Empty));

        CreateMap<OrdenTaller, OrdenTallerDto>()
            .ForMember(dest => dest.VehiculoInfo,
                opt => opt.MapFrom(src => src.Vehiculo != null
                    ? $"{src.Vehiculo.Patente} - {src.Vehiculo.Marca} {src.Vehiculo.Modelo}"
                    : string.Empty))
            .ForMember(dest => dest.DetallesRepuestos,
                opt => opt.MapFrom(src => src.RepuestosUtilizados));

        CreateMap<OrdenTallerDto, OrdenTaller>()
            .ForMember(dest => dest.Vehiculo, opt => opt.Ignore())
            .ForMember(dest => dest.RepuestosUtilizados, opt => opt.Ignore());
    }
}