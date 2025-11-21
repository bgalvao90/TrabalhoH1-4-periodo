using AutoMapper;
using Projeto.API.Dtos.MatriculaDto;
using Projeto.Domain.Entidades;

namespace Projeto.API.Dtos.Mapping
{
    public class MatriculaDtoMappingProfile : Profile
    {
                public MatriculaDtoMappingProfile()
        {
            CreateMap<NovaMatriculaRequest, Matricula>()
                .ForMember(dest => dest.IdAluno, opt => opt.MapFrom(src => src.IdAluno))
                .ForMember(dest => dest.IdCurso, opt => opt.MapFrom(src => src.IdCurso))
                .ForMember(dest => dest.Ativa, opt => opt.MapFrom(src => src.Ativa));

            CreateMap<AtualizarMatriculaRequest, Matricula>()
                .ForMember(dest => dest.IdAluno, opt => opt.MapFrom(src => src.IdAluno))
                .ForMember(dest => dest.IdCurso, opt => opt.MapFrom(src => src.IdCurso))
                .ForMember(dest => dest.Ativa, opt => opt.MapFrom(src => src.Ativa));
        }
    }
}
