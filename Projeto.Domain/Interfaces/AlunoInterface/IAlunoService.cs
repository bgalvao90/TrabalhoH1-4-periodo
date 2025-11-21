using Projeto.Domain.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto.Domain.Interfaces.AlunoInterface
{
    public interface IAlunoService
    {
        public Task<Aluno> Adicionar(Aluno aluno);
        public Task<Aluno> Atualizar(Aluno aluno);
        Task Deletar(int idAluno);
        public Task<List<Aluno>> ObterTodos();
        public Task<Aluno> ObterPorId(int idAluno);
        public Task<Aluno> ObterPorCpf(string cpf);

        public Task<Aluno> ObterPorMatricula(string matricula);
    }
}
