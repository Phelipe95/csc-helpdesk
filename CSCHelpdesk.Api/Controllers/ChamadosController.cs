using CSCHelpdesk.Api.Data;
using CSCHelpdesk.Api.Models;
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
}