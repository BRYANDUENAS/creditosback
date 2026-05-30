using AutoMapper;
using CrediFlow.Application.Features.Operaciones.DTOs;
using CrediFlow.Domain.Entities;

namespace CrediFlow.Application.Common.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Operacion, OperacionDto>()
            .ForMember(d => d.TipoCreditoNombre, o => o.MapFrom(s => s.TipoCredito != null ? s.TipoCredito.Nombre : ""))
            .ForMember(d => d.EstadoNombre, o => o.MapFrom(s => s.Estado != null ? s.Estado.Nombre : ""))
            .ForMember(d => d.EstadoColor, o => o.MapFrom(s => s.Estado != null ? s.Estado.Color : null))
            .ForMember(d => d.FechaFin, o => o.MapFrom(s => s.FechaInicio.AddMonths(s.PlazoMeses)));

        CreateMap<OperacionCreateDto, Operacion>();
        CreateMap<OperacionUpdateDto, Operacion>();
    }
}
