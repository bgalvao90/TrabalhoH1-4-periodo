using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Projeto.Domain.Entidades;

namespace Projeto.Domain.Interfaces.CursoInterface
{
    public interface ICursoRepository
    {
        Task<Curso> Adicionar(Curso curso);
        Task<Curso> Atualizar(Curso curso);
        Task Deletar(Curso curso);
        Task<List<Curso>> ObterTodos();
        Task<Curso> ObterPorId(int idCurso);
        Task<Curso> ObterPorNome(string nome);
        Task<List<Curso>> ObterPorNomeCoordenador(string nomeCoordenador);
    }
}
