using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Projeto.Domain.Interfaces.MatriculaInterface;
using AutoMapper;
using Projeto.API.Dtos.MatriculaDto;
using Projeto.Domain.Entidades;

namespace Projeto.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MatriculaController : ControllerBase
    {
        private readonly IMatriculaService _matriculaService;
        private readonly IMapper _mapper;
        public MatriculaController(IMatriculaService matriculaService, IMapper mapper)
        {
            _matriculaService = matriculaService;
            _mapper = mapper;
        }

        [HttpGet("ObterTodos")]
        public async Task<ActionResult> ObterTodos()
        {
            try
            {
                var matriculas = await _matriculaService.ObterTodas();
                if (matriculas == null || !matriculas.Any())
                    return NotFound("Nenhuma matrícula encontrada.");
                return Ok(matriculas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno do servidor: {ex.Message}");
            }
        }

        [HttpGet("ObterPorId/{idAluno}/{idCurso}")]
        public async Task<ActionResult> ObterPorId(int idAluno, int idCurso)
        {
            try
            {
                var matricula = await _matriculaService.ObterPorAlunoCurso(idAluno, idCurso);
                if (matricula == null)
                    return NotFound("Matrícula não encontrada.");
                return Ok(matricula);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno do servidor: {ex.Message}");
            }
        }

        [HttpGet("ObterPorAluno/{idAluno}")]
        public async Task<ActionResult> ObterPorAluno(int idAluno)
        {
            try
            {
                var matriculas = await _matriculaService.ObterTodasPorAluno(idAluno);
                if (matriculas == null || !matriculas.Any())
                    return NotFound("Nenhuma matrícula encontrada para o aluno informado.");
                return Ok(matriculas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno do servidor: {ex.Message}");
            }
        }

        [HttpGet("ObterPorCurso/{idCurso}")]
        public async Task<ActionResult> ObterPorCurso(int idCurso)
        {
            try
            {
                var matriculas = await _matriculaService.ObterTodasPorCurso(idCurso);
                if (matriculas == null || !matriculas.Any())
                    return NotFound("Nenhuma matrícula encontrada para o curso informado.");
                return Ok(matriculas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno do servidor: {ex.Message}");
            }
        }

        [HttpPost("Adicionar")]
        public async Task<ActionResult<NovaMatriculaRequest>> Adicionar(NovaMatriculaRequest novaMatriculaRequest)
        {
            try
            {
                var matricula = _mapper.Map<Matricula>(novaMatriculaRequest);
                var novaMatricula = await _matriculaService.Adicionar(matricula);
                if (matricula is null)
                    return BadRequest("Não foi possível adicionar essa matricula");
                return CreatedAtAction(nameof(ObterPorId), new {idAluno = novaMatricula.IdAluno, idCurso = novaMatricula.IdCurso }, novaMatricula);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno do servidor: {ex.Message}");
            }
        }

        [HttpPut("Atualizar/{idAluno}/{IdCurso}")]
        public async Task<ActionResult<AtualizarMatriculaRequest>> Atualizar(int idAluno, int IdCurso, 
                                                                            [FromBody] AtualizarMatriculaRequest atualizarMatriculaRequest)
        {
            try
            {
                if (idAluno != atualizarMatriculaRequest.IdAluno || IdCurso != atualizarMatriculaRequest.IdCurso)
                    return BadRequest("ID invalido");

                var matricula = _mapper.Map<Matricula>(atualizarMatriculaRequest);
                var matriculaAtualizada = await _matriculaService.Atualizar(matricula);
                if (matriculaAtualizada is null)
                    return NotFound("Não foi possível atualizar a matrícula.");
                return Ok("Matricula atualizada com sucesso!");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno do servidor: {ex.Message}");
            }
        }
    }
}
