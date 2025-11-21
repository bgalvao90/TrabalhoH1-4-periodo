namespace Projeto.API.Dtos.MatriculaDto
{
    public class AtualizarMatriculaRequest
    {
        public int IdAluno { get; set; }
        public int IdCurso { get; set; }
        public bool Ativa { get; set; }
    }
}
