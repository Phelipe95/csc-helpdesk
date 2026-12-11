using CSCHelpdesk.Api.Data;
using CSCHelpdesk.Api.Models;
using CSCHelpdesk.Api.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CSCHelpdesk.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChamadosController : ControllerBase
{
    private readonly CscHelpdeskDbContext _context;
    private readonly ILogger<ChamadosController> _logger;

    public ChamadosController(
        CscHelpdeskDbContext context ,
        ILogger<ChamadosController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Chamado>>> GetTodos()
    {
        var chamados = await _context.Chamados
            .OrderByDescending(chamado => chamado.DataAbertura)
            .ToListAsync();
        
        return Ok(chamados);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Chamado>> GetPorId(int id)
    {
        var chamado = await _context.Chamados.FindAsync(id);

        if (chamado is null)
        {
            _logger.LogWarning("Chamado {ChamadoId} não encontrado.", id);

            return NotFound();
        }

        return Ok(chamado);
    }

    [HttpPost]
    public async Task<ActionResult<Chamado>> Criar(CriarChamadoDto dto)
    {
        
        var chamado = new Chamado
        {
            Titulo = dto.Titulo,
            Descricao = dto.Descricao,
            Solicitante = dto.Solicitante,
            Prioridade = dto.Prioridade,
        };

        _context.Chamados.Add(chamado);
        await _context.SaveChangesAsync();
        _logger.LogInformation(
            "Chamado {ChamadoId} criado com prioridade {Prioridade}.",
            chamado.Id,
            chamado.Prioridade
        );

        return CreatedAtAction(
            nameof(GetPorId),
            new { id = chamado.Id },
            chamado);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(
        int id,
        AtualizarChamadoDto dto)
    {
        var chamado = await _context.Chamados.FindAsync(id);

        if (chamado is null)
        {
            _logger.LogWarning(
                "Tentativa de atualizar chamado inexistente {ChamadoId}.",
                id);

            return NotFound();
        }

        chamado.Titulo = dto.Titulo;
        chamado.Descricao = dto.Descricao;
        chamado.Solicitante = dto.Solicitante;
        chamado.Prioridade = dto.Prioridade;
        chamado.Status = dto.Status;

        await _context.SaveChangesAsync();
        _logger.LogInformation(
            "Chamado {ChamadoId} atualizado para o status {Status}.",
            chamado.Id,
            chamado.Status);

        return Ok(chamado);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        var chamado = await _context.Chamados.FindAsync(id);

        if (chamado is null)
        {
            _logger.LogWarning(
                "Tentativa de excluir chamado inexistente {ChamadoId}.",
                id);

            return NotFound();
        }

        _context.Chamados.Remove(chamado);
        await _context.SaveChangesAsync();
        _logger.LogInformation(
            "Chamado {ChamadoId} excluído.",
            id);

        return NoContent();
    }
}