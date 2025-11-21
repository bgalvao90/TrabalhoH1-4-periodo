using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto.Domain.Entidades
{
    public class Matricula
    {
        public Matricula()
            { }

        public Matricula(int idAluno, int idCurso, DateOnly dataMatricula, bool ativa)
        {
            IdAluno = idAluno;
            IdCurso = idCurso;
            DataMatricula = dataMatricula;
            Ativa = ativa;
        }

        public int IdAluno { get; set; }
        public int IdCurso { get; set; }
        public DateOnly DataMatricula { get; set; }
        public bool Ativa { get; set; }

        public virtual Aluno? Aluno { get; set; }
        public virtual Curso? Curso { get; set; }
    }
}
