using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Projeto.Domain.Entidades;

namespace Projeto.Domain.Interfaces.MatriculaInterface
{
    public interface IMatriculaRepository
    {
        Task<Matricula> Adicionar(Matricula matricula);
        Task<Matricula> Atualizar(Matricula matricula);
        Task<List<Matricula>> ObterTodas();
        Task<List<Matricula>> ObterTodasPorAluno(int idAluno);
        Task<List<Matricula>> ObterTodasPorCurso(int idCurso);
        Task<Matricula> ObterPorAlunoCurso(int idAluno,  int idCurso);
    }
}
