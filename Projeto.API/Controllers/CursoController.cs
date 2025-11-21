using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Projeto.API.Dtos.CursoDto;
using Projeto.Domain.Entidades;
using Projeto.Domain.Interfaces.CursoInterface;

namespace Projeto.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CursoController : ControllerBase
    {
        private readonly ICursoService _cursoService;
        private readonly IMapper _mapper;
        public CursoController(ICursoService cursoService, IMapper mapper)
        {
            _cursoService = cursoService;
            _mapper = mapper;
        }

        [HttpGet("ObterTodos")]
        public async Task<ActionResult> ObterTodos()
        {
            try
            {
                var cursos = await _cursoService.ObterTodos();
                if (cursos == null || !cursos.Any())
                    return NotFound("Nenhum curso encontrado.");
                return Ok(cursos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno do servidor: {ex.Message}");
            }
        }

        [HttpGet("ObterPorId/{idCurso}")]
        public async Task<ActionResult> ObterPorId(int idCurso)
        {
            try
            {
                var curso = await _cursoService.ObterPorId(idCurso);
                if (curso == null)
                    return NotFound("Curso não encontrado.");
                return Ok(curso);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno do servidor: {ex.Message}");
            }

        }

        [HttpPost("Adicionar")]
        public async Task<ActionResult<NovoCursoRequest>> Adicionar([FromBody] NovoCursoRequest cursoRequest)
        {
            try
            {
                var curso = _mapper.Map<Curso>(cursoRequest);
                var novoCurso = await _cursoService.Adicionar(curso);
                if (novoCurso == null)
                    return BadRequest("Não foi possível adicionar o curso.");
                return CreatedAtAction(nameof(ObterPorId), new { idCurso = novoCurso.IdCurso }, novoCurso);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno do servidor: {ex.Message}");
            }
        }

        [HttpPut("atualizar/{idCurso}")]
        public async Task<ActionResult<AtualizarCursoRequest>> Atualizar(int idCurso, [FromBody] AtualizarCursoRequest cursoRequest)
        {
            try
            {
                if (idCurso != cursoRequest.IdCurso)
                    return BadRequest("ID do curso inválido.");
                var curso = _mapper.Map<Curso>(cursoRequest);
                var cursoAtualizado = await _cursoService.Atualizar(curso);
                if (cursoAtualizado == null)
                    return NotFound("Não foi possível atualizar o curso.");
                return Ok(cursoAtualizado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno do servidor: {ex.Message}");
            }
        }

        [HttpDelete("deletar/{idCurso}")]
        public async Task<ActionResult> Deletar(int idCurso)
        {
            try
            {
                await _cursoService.Deletar(idCurso);
                return Ok("Curso deletado com sucesso.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno do servidor: {ex.Message}");
            }
        }
    }
}
