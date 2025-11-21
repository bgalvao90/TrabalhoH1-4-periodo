using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Projeto.Domain.Entidades;

namespace Projeto.Domain.Interfaces.CursoInterface
{
    public interface ICursoService
    {
        Task<Curso> Adicionar(Curso curso);
        Task<Curso> Atualizar(Curso curso);
        Task Deletar(int idCurso);
        Task<List<Curso>> ObterTodos();
        Task<Curso> ObterPorId(int idCurso);
        Task<Curso> ObterPorNome(string nome);
        Task<List<Curso>> ObterPorNomeCoordenador(string nomeCoordenador);
    }
}
