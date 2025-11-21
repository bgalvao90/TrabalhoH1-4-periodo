using Microsoft.EntityFrameworkCore;
using Projeto.Data.Context;
using Projeto.Domain.Entidades;
using Projeto.Domain.Interfaces.AlunoInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto.Data.Repositorios.AlunoRepository
{
    public class AlunoRepository : IAlunoRepository
    {
        private readonly AppDbContext _context;

        public AlunoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Aluno> Adicionar(Aluno aluno)
        {
            _context.Aluno.Add(aluno);
            await _context.SaveChangesAsync();
            return aluno;
        }

        public async Task<Aluno> Atualizar(Aluno aluno)
        {
            var alunoExistente = await _context.Aluno.FirstOrDefaultAsync(a => a.idAluno == aluno.idAluno);
            if (alunoExistente != null)
            {
                alunoExistente.Atualizar(aluno.nome, aluno.cpf, aluno.matricula, aluno.email);
                await _context.SaveChangesAsync();
            }
            return alunoExistente;
        }

        public async Task Deletar(int idAluno)
        {
            var aluno = await _context.Aluno.FirstOrDefaultAsync(a => a.idAluno == idAluno);
            if (aluno != null)
            {
                _context.Aluno.Remove(aluno);
                await _context.SaveChangesAsync();
            }
        }

        public override bool Equals(object? obj)
        {
            return base.Equals(obj);
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public async Task<Aluno> ObterPorCpf(string cpf)
        {
            return await _context.Aluno.AsNoTracking().FirstOrDefaultAsync(a => a.cpf == cpf);
        }

        public async Task<Aluno> ObterPorId(int idAluno)
        {
            return await _context.Aluno.AsNoTracking().FirstOrDefaultAsync(a => a.idAluno == idAluno);
        }

        public async Task<Aluno> ObterPorMatricula(string matricula)
        {
            return await _context.Aluno.AsNoTracking().FirstOrDefaultAsync(a => a.matricula == matricula);
        }

        public async Task<List<Aluno>> ObterTodos()
        {
            return await _context.Aluno.AsNoTracking().ToListAsync();
        }

        public override string? ToString()
        {
            return base.ToString();
        }
    }
}
