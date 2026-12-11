using CSCHelpdesk.Api.Data;
using CSCHelpdesk.Api.Models;
using CSCHelpdesk.Api.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CSCHelpdesk.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChamadosController : ControllerBase
{
    private readonly CscHelpdeskDbContext _context;

    public ChamadosController(CscHelpdeskDbContext context)
    {
        _context = context;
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
            return NotFound();
        }

        chamado.Titulo = dto.Titulo;
        chamado.Descricao = dto.Descricao;
        chamado.Solicitante = dto.Solicitante;
        chamado.Prioridade = dto.Prioridade;
        chamado.Status = dto.Status;

        await _context.SaveChangesAsync();

        return Ok(chamado);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        var chamado = await _context.Chamados.FindAsync(id);

        if (chamado is null)
        {
            return NotFound();
        }

        _context.Chamados.Remove(chamado);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}