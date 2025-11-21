using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Projeto.Data.Context;
using Projeto.Domain.Entidades;
using Projeto.Domain.Interfaces.MatriculaInterface;

namespace Projeto.Data.Repositorios.MatriculaRepositories
{
    public class MatriculaRepository : IMatriculaRepository
    {
        private readonly AppDbContext _context;
        public MatriculaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Matricula> Adicionar(Matricula matricula)
        {
            await _context.Matricula.AddAsync(matricula);
            await _context.SaveChangesAsync();
            return matricula;
        }

        public async Task<Matricula> Atualizar(Matricula matricula)
        {
            _context.Matricula.Update(matricula);
            await _context.SaveChangesAsync();
            return matricula;
        }

        public async Task<Matricula> ObterPorAlunoCurso(int idAluno, int idCurso)
        {
            return await _context.Matricula.AsNoTracking().Where(m => m.IdAluno == idAluno &&
                                                    m.IdCurso == idCurso)
                .Include(a => a.Aluno)
                .Include(c => c.Curso)
                .FirstOrDefaultAsync();
        }

        public async Task<List<Matricula>> ObterTodas()
        {
            return await _context.Matricula.AsNoTracking()
                    .Include(a => a.Aluno)
                    .Include(c => c.Curso)
                    .ToListAsync();
        }

        public async Task<List<Matricula>> ObterTodasPorAluno(int idAluno)
        {
            return await _context.Matricula.AsNoTracking().Where(m => m.IdAluno == idAluno)
                    .Include(a => a.Aluno)
                    .Include(c => c.Curso)
                    .ToListAsync();
        }

        public async Task<List<Matricula>> ObterTodasPorCurso(int idCurso)
        {
            return await _context.Matricula.AsNoTracking().Where(m => m.IdCurso == idCurso)
                .Include(a => a.Aluno)
                .Include(c => c.Curso)
                .ToListAsync();
        }
    }
}
