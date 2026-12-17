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
    }
}