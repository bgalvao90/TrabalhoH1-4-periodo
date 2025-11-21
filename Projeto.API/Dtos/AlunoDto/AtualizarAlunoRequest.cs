namespace Projeto.API.Dtos.AlunoDto
{
    public class AtualizarAlunoRequest
    {
        public int idAluno { get; set; }
        public string nome { get; set; }
        public string cpf { get; set; }
        public string matricula { get; set; }
        public string email { get; set; }
    }
}
