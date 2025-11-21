using AutoMapper;
using Projeto.API.Dtos.CursoDto;
using Projeto.Domain.Entidades;

namespace Projeto.API.Dtos.Mapping
{
    public class CursoDtoMappingProfile : Profile
    {
                public CursoDtoMappingProfile()
        {
            CreateMap<NovoCursoRequest, Curso>()
                .ForMember(dest => dest.IdCurso, opt => opt.MapFrom(src => 0))
                .ForMember(dest => dest.Nome, opt => opt.MapFrom(src => src.Nome))
                .ForMember(dest => dest.NomeCoordenador, opt => opt.MapFrom(src => src.NomeCoordenador))
                .ForMember(dest => dest.Ativo, opt => opt.MapFrom(src => src.Ativo));
            CreateMap<AtualizarCursoRequest, Curso>()
                .ForMember(dest => dest.IdCurso, opt => opt.MapFrom(src => src.IdCurso))
                .ForMember(dest => dest.Nome, opt => opt.MapFrom(src => src.Nome))
                .ForMember(dest => dest.NomeCoordenador, opt => opt.MapFrom(src => src.NomeCoordenador))
                .ForMember(dest => dest.Ativo, opt => opt.MapFrom(src => src.Ativo));
        }
    }
}
