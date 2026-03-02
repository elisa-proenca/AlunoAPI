using AlunoApi.Application.Interfaces;
using AlunoApi.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using AlunoApi.Application.DTOs;

namespace AlunoApi.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AlunoController : ControllerBase
    {
        private readonly IAlunoService _alunoService;

        public AlunoController(IAlunoService alunoService)
        {
            _alunoService = alunoService;
        }

        [HttpPost("Matricular")]
        public IActionResult Matricular([FromBody] CreateAlunoDTO newAluno)
        {
            try
            {
                _alunoService.Matricular(newAluno);
                return Ok("Aluno matriculado com sucesso.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("Listar")]
        public IActionResult Get()
        {
            return Ok(_alunoService.GetAllAlunos());    
        }
        [HttpGet("BuscarPorEmail")]
        public IActionResult GetByEmail(string email)
        {
            try
            {
                var aluno = _alunoService.GetAlunoByEmail(email);
                return Ok(aluno);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPatch("Atualizar")]
        public IActionResult Atualizar(string emailAtual, [FromBody] UpdateAlunoDTO updatedAluno)
        {
            try
            {
                _alunoService.AtualizarAluno(emailAtual, updatedAluno);
                return Ok("Aluno atualizado com sucesso.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}   