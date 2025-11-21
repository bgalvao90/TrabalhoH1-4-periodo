using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Projeto.API.Dtos.AlunoDto;
using Projeto.Domain.Entidades;
using Projeto.Domain.Interfaces.AlunoInterface;

namespace Projeto.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlunoController : ControllerBase
    {
        private readonly IAlunoService _alunoService;
        private readonly IMapper _mapper;
        public AlunoController(IAlunoService alunoService, IMapper mapper)
        {
            _alunoService = alunoService;
            _mapper = mapper;
        }
        [HttpGet("obter-todos")]
        public async Task<ActionResult> ObterTodos()
        {
            try
            {
                var alunos = await _alunoService.ObterTodos();
                if (alunos is null)
                    return NotFound("Nenhum aluno encontrado.");
                return Ok(alunos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("obter-por-id/{idAluno}")]
        public async Task<ActionResult> ObterPorId(int idAluno)
        {
            try
            {
                var aluno = await _alunoService.ObterPorId(idAluno);
                if (aluno is null)
                    return NotFound("Aluno não encontrado.");
                return Ok(aluno);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpGet("obter-por-cpf/{cpf}")]
        public async Task<ActionResult> ObterPorCpf(string cpf)
        {
            try
            {
                var aluno = await _alunoService.ObterPorCpf(cpf);
                if (aluno is null)
                    return NotFound($"Aluno com CPF: {cpf} não encontrado.");
                return Ok(aluno);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("obter-por-matricula/{matricula}")]
        public async Task<ActionResult> ObterPorMatricula(string matricula)
        {
            try
            {
                var aluno = await _alunoService.ObterPorMatricula(matricula);
                if (aluno is null)
                    return NotFound($"Aluno com matrícula: {matricula} não encontrado.");
                return Ok(aluno);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("adicionar")]
        public async Task<ActionResult<NovoAlunoRequest>> Adicionar([FromBody] NovoAlunoRequest alunoRequest)
        {
            try
            {
                var aluno = _mapper.Map<Aluno>(alunoRequest);

                var novoAluno = await _alunoService.Adicionar(aluno);
                if(novoAluno is null)
                    return NotFound("Não foi possível adicionar o aluno.");
                
                return CreatedAtAction(nameof(ObterPorCpf), new {cpf = novoAluno.cpf}, new {aluno = novoAluno});
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("atualizar/{idAluno}")]
        public async Task<ActionResult<AtualizarAlunoRequest>> Atualizar(int idAluno, [FromBody] AtualizarAlunoRequest alunoRequest)
        {
            try
            {
                if (idAluno != alunoRequest.idAluno)
                    return BadRequest("ID do aluno inválido.");

                var aluno = _mapper.Map<Aluno>(alunoRequest);

                await _alunoService.Atualizar(aluno);

                return Ok("Aluno atualizado com sucesso.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("deletar/{idAluno}")]
        public async Task<ActionResult> Deletar(int idAluno)
        {
            try
            {
                await _alunoService.Deletar(idAluno);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}