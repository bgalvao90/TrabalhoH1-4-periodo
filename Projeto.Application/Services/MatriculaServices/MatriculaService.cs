using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Projeto.Domain.Entidades;
using Projeto.Domain.Interfaces.CursoInterface;
using Projeto.Domain.Interfaces.MatriculaInterface;

namespace Projeto.Application.Services.MatriculaServices
{
    public class MatriculaService : IMatriculaService
    {
        private readonly IMatriculaRepository _matriculaRepository;
        private readonly ICursoRepository _cursoRepository;
        public MatriculaService(IMatriculaRepository matriculaRepository, ICursoRepository cursoRepository)
        {
            _matriculaRepository = matriculaRepository;
            _cursoRepository = cursoRepository;
        }

        public async Task<Matricula> Adicionar(Matricula matricula)
        {
            var matriculaExistente = await _matriculaRepository.ObterPorAlunoCurso(matricula.IdAluno, matricula.IdCurso);
            if (matriculaExistente != null)
            {
                throw new Exception("Aluno já matriculado neste curso.");
            }
            var curso = await _cursoRepository.ObterPorId(matricula.IdCurso);
            if (curso?.Ativo == false)
            {
                throw new Exception("Não é possível matricular em um curso inativo.");
            }

            matricula.DataMatricula = DateOnly.FromDateTime(DateTime.Now);
            return await _matriculaRepository.Adicionar(matricula);
        }

        public async Task<Matricula> Atualizar(Matricula matricula)
        {
            var matriculaExistente = await _matriculaRepository.ObterPorAlunoCurso(matricula.IdAluno, matricula.IdCurso);
            if (matriculaExistente == null)
            {
                throw new Exception("Matrícula não encontrada para atualização.");
            }
            matricula.DataMatricula = matriculaExistente.DataMatricula;
            return await _matriculaRepository.Atualizar(matricula);
        }

        public async Task<Matricula> ObterPorAlunoCurso(int idAluno, int idCurso)
        {
            var matricula = await _matriculaRepository.ObterPorAlunoCurso(idAluno, idCurso);
            if (matricula == null)
            {
                throw new Exception("Matrícula não encontrada.");
            }
            return matricula;
        }

        public async Task<List<Matricula>> ObterTodas()
        {
            var matriculas = await _matriculaRepository.ObterTodas();
            if (matriculas == null || matriculas.Count == 0)
            {
                throw new Exception("Nenhuma matrícula encontrada.");
            }
            return matriculas;
        }

        public async Task<List<Matricula>> ObterTodasPorAluno(int idAluno)
        {
            var matriculas = await _matriculaRepository.ObterTodasPorAluno(idAluno);
            if (matriculas == null || matriculas.Count == 0)
            {
                throw new Exception("Nenhuma matrícula encontrada para este aluno.");
            }
            return matriculas;
        }

        public async Task<List<Matricula>> ObterTodasPorCurso(int idCurso)
        {
            var matriculas = await _matriculaRepository.ObterTodasPorCurso(idCurso);
            if (matriculas == null || matriculas.Count == 0)
            {
                throw new Exception("Nenhuma matrícula encontrada para este curso.");
            }
            return matriculas;
        }
    }
}
