using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto.Domain.Entidades
{
    public class Curso
    {
        public Curso() { }
        public Curso(int idCurso, string nome, string nomeCoordenador, bool ativo)
        {
            IdCurso = idCurso;
            Nome = nome;
            NomeCoordenador = nomeCoordenador;
            Ativo = ativo;
        }
        public int IdCurso { get; set; }
        public string Nome { get; set; }
        public string NomeCoordenador { get; set; }
        public bool Ativo { get; set; }
    }
}
