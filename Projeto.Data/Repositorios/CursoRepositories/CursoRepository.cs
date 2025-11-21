using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Projeto.Data.Context;
using Projeto.Domain.Entidades;
using Projeto.Domain.Interfaces.CursoInterface;

namespace Projeto.Data.Repositorios.CursoRepositories
{
    public class CursoRepository : ICursoRepository
    {
        private readonly AppDbContext _context;
        public CursoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Curso> Adicionar(Curso curso)
        {
            await _context.Curso.AddAsync(curso);
            await _context.SaveChangesAsync();
            return curso;
        }

        public async Task<Curso> Atualizar(Curso curso)
        {
            _context.Curso.Update(curso);
            await _context.SaveChangesAsync();
            return curso;
        }

        public async Task Deletar(Curso curso)
        {
            _context.Curso.Remove(curso);
            await _context.SaveChangesAsync();
        }

        public async Task<Curso> ObterPorId(int idCurso)
        {
            return await _context.Curso.AsNoTracking().Where(c => c.IdCurso == idCurso).FirstOrDefaultAsync();
        }

        public async Task<Curso> ObterPorNome(string nome)
        {
            return await _context.Curso.AsNoTracking().Where(c => c.Nome.ToLower().Contains(nome)).FirstOrDefaultAsync();
        }

        public async Task<List<Curso>> ObterPorNomeCoordenador(string nomeCoordenador)
        {
            return await _context.Curso.AsNoTracking().Where(c => c.NomeCoordenador.ToLower().Contains(nomeCoordenador)).ToListAsync();
        }

        public async Task<List<Curso>> ObterTodos()
        {
                return await _context.Curso.AsNoTracking().ToListAsync();
        }
    }
}
