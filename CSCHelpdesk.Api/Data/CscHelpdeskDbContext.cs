using CSCHelpdesk.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CSCHelpdesk.Api.Data;

public class CscHelpdeskDbContext : DbContext
{
    public CscHelpdeskDbContext(
        DbContextOptions<CscHelpdeskDbContext> options) 
        : base(options)
    {
    }

    public DbSet<Chamado> Chamados => Set<Chamado>();
}