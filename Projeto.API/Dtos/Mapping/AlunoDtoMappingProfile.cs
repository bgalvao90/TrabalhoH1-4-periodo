using AutoMapper;
using Projeto.API.Dtos.AlunoDto;
using Projeto.Domain.Entidades;

namespace Projeto.API.Dtos.Mapping
{
    public class AlunoDtoMappingProfile : Profile
    {
        public AlunoDtoMappingProfile()
        {
            CreateMap<NovoAlunoRequest, Aluno>()
                .ForMember(dest => dest.idAluno,
                    opt => opt.MapFrom(src => 0))
                .ForMember(dest => dest.nome,
                    opt => opt.MapFrom(src => src.nome))
                .ForMember(dest => dest.cpf,
                    opt => opt.MapFrom(src => src.cpf))
                .ForMember(dest => dest.matricula,
                    opt => opt.MapFrom(src => src.matricula))
                .ForMember(dest => dest.email,
                    opt => opt.MapFrom(src => src.email));


            CreateMap<AtualizarAlunoRequest, Aluno>()
                .ForMember(dest => dest.idAluno,
                    opt => opt.MapFrom(src => src.idAluno))
                .ForMember(dest => dest.nome,
                    opt => opt.MapFrom(src => src.nome))
                .ForMember(dest => dest.cpf,
                    opt => opt.MapFrom(src => src.cpf))
                .ForMember(dest => dest.matricula,
                    opt => opt.MapFrom(src => src.matricula))
                .ForMember(dest => dest.email,
                    opt => opt.MapFrom(src => src.email));

        }
    }
}
