using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Projeto.Domain.Entidades;
using Projeto.Domain.Interfaces.AlunoInterface;
using Projeto.Domain.Interfaces.CursoInterface;

namespace Projeto.Application.Services.CursoServices
{
    public class CursoService : ICursoService
    {
        private readonly ICursoRepository _cursoRepository;

        public CursoService(ICursoRepository cursoRepository)
        {
            _cursoRepository = cursoRepository;
        }

        public async Task<Curso> Adicionar(Curso curso)
        {
            var buscarCurso =  await _cursoRepository.ObterPorNome(curso.Nome);
            if(buscarCurso != null)
            {
                throw new Exception("Já existe um curso cadastrado com esse nome.");
            }

            await _cursoRepository.Adicionar(curso);
            return curso;
        }

        public async Task<Curso> Atualizar(Curso curso)
        {
            var cursoAtualizado = await _cursoRepository.ObterPorId(curso.IdCurso);
            if(cursoAtualizado == null)
            {
                throw new Exception("Curso não encontrado.");
            }
            return await _cursoRepository.Atualizar(curso);
            

        }

        public async Task Deletar(int idCurso)
        {
            var cursoDeletado = await _cursoRepository.ObterPorId(idCurso);
            if(cursoDeletado == null)
            {
                throw new Exception("Curso não encontrado.");
            }
            await _cursoRepository.Deletar(cursoDeletado);
        }

        public async Task<Curso> ObterPorId(int idCurso)
        {
            var curso = await _cursoRepository.ObterPorId(idCurso);
            if(curso == null)
            {
                throw new Exception("Curso não encontrado.");
            }
            return curso;
        }

        public async Task<Curso> ObterPorNome(string nome)
        {
            var curso = await _cursoRepository.ObterPorNome(nome);
            if(curso == null)
            {
                throw new Exception("Curso não encontrado.");
            }
            return curso;
        }

        public async Task<List<Curso>> ObterPorNomeCoordenador(string nomeCoordenador)
        {
            var cursos = await _cursoRepository.ObterPorNomeCoordenador(nomeCoordenador);
            if(cursos == null || !cursos.Any())
            {
                throw new Exception("Nenhum curso encontrado.");
            }
            return cursos;
        }

        public async Task<List<Curso>> ObterTodos()
        {
            var cursos = await _cursoRepository.ObterTodos();
            if(cursos == null || !cursos.Any())
            {
                throw new Exception("Nenhum curso encontrado.");
            }
            return cursos;
        }
    }
}
