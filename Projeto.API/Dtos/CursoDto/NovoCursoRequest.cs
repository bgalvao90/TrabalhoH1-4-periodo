namespace Projeto.API.Dtos.CursoDto
{
    public class NovoCursoRequest
    {
        public string Nome { get; set; }
        public string NomeCoordenador { get; set; }
        public bool Ativo { get; set; }
    }
}
