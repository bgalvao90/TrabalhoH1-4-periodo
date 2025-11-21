using Projeto.Domain.Entidades;
using Projeto.Domain.Interfaces.AlunoInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto.Application.Services.AlunoServices
{
    public class AlunoService : IAlunoService
    {
        private readonly IAlunoRepository _alunoRepository;

        public AlunoService(IAlunoRepository alunoRepository)
        {
            _alunoRepository = alunoRepository;
        }

        public async Task<Aluno> Adicionar(Aluno aluno)
        {
            var buscaAluno = await _alunoRepository
                .ObterPorCpf(aluno.cpf);
            if(buscaAluno != null)
            {
                throw new Exception("Já existe um aluno " +
                    "cadastrado com esse CPF.");
            }
            buscaAluno = await _alunoRepository
                .ObterPorMatricula(aluno.matricula);
            if(buscaAluno != null)
            {
                throw new Exception("Já existe um aluno " +
                    "cadastrado com essa matrícula.");
            }
            await _alunoRepository.Adicionar(aluno);
            return aluno;
        }

        public async Task<Aluno> Atualizar(Aluno aluno)
        {
            var buscaAluno = await _alunoRepository
                .ObterPorId(aluno.idAluno);

            if(buscaAluno == null)
            {
                throw new Exception("Aluno não encontrado.");
            }
             
            await _alunoRepository.Atualizar(aluno);
            return aluno;
        }

        public async Task Deletar(int idAluno)
        {
            var buscaAluno = await _alunoRepository
                .ObterPorId(idAluno);
            if(buscaAluno == null)
            {
                throw new Exception("Aluno não encontrado.");
            }
           await _alunoRepository.Deletar(idAluno);
        }

        public async Task<Aluno> ObterPorCpf(string cpf)
        {
            var buscarAluno = await _alunoRepository
                .ObterPorCpf(cpf);
            if(buscarAluno == null)
            {
                throw new Exception("Aluno não encontrado.");
            }
            return buscarAluno;
        }

        public async Task<Aluno> ObterPorId(int idAluno)
        {
            var buscarAluno = await _alunoRepository
                .ObterPorId(idAluno);  
            if(buscarAluno == null)
                throw new Exception("Aluno não encontrado.");

            return buscarAluno;
        }

        public async Task<Aluno> ObterPorMatricula(string matricula)
        {
           var buscarAluno = await _alunoRepository
                .ObterPorMatricula(matricula);

            if(buscarAluno == null)
                throw new Exception("Aluno não encontrado.");

            return buscarAluno;
        }

        public async Task<List<Aluno>> ObterTodos()
        {
           var buscarAlunos = await _alunoRepository
                .ObterTodos();

            if(buscarAlunos == null)
                throw new Exception("Nenhum aluno encontrado.");

            return buscarAlunos;
        }
    }
}
