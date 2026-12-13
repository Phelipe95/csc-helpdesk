using CSCHelpdesk.Api.Controllers;
using CSCHelpdesk.Api.Data;
using CSCHelpdesk.Api.Dtos;
using CSCHelpdesk.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace CSCHelpdesk.Api.Tests;

public class ChamadosControllerTests
{
    [Fact]
    public async Task GetPorId_DeveRetornarNotFound_QuandoChamadoNaoExiste()
    {
        await using var conexao = new SqliteConnection("Data Source=:memory:");
        await conexao.OpenAsync();

        var opcoes = new DbContextOptionsBuilder<CscHelpdeskDbContext>()
            .UseSqlite(conexao)
            .Options;

        await using var contexto = new CscHelpdeskDbContext(opcoes);
        await contexto.Database.EnsureCreatedAsync();

        var controller = new ChamadosController(
            contexto,
            NullLogger<ChamadosController>.Instance);

        var resultado = await controller.GetPorId(999);

        Assert.IsType<NotFoundResult>(resultado.Result);
    }

    [Fact]
    public async Task Criar_DeveSalvarChamadoERetornarCreatedAtAction()
    {
        await using var conexao = new SqliteConnection("Data Source=:memory:");
        await conexao.OpenAsync();

        var opcoes = new DbContextOptionsBuilder<CscHelpdeskDbContext>()
            .UseSqlite(conexao)
            .Options;

        await using var contexto = new CscHelpdeskDbContext(opcoes);
        await contexto.Database.EnsureCreatedAsync();

        var controller = new ChamadosController(
            contexto,
            NullLogger<ChamadosController>.Instance);

        var dto = new CriarChamadoDto
        {
            Titulo = "Teste de criacao",
            Descricao = "Chamado criado pelo teste",
            Solicitante = "Phelipe",
            Prioridade = "Normal"
        };

        var resultado = await controller.Criar(dto);

        var resposta = Assert.IsType<CreatedAtActionResult>(resultado.Result);
        Assert.Equal(201, resposta.StatusCode);

        var salvo = await contexto.Chamados.SingleAsync();
        Assert.Equal(dto.Titulo, salvo.Titulo);
        Assert.Equal("Aberto", salvo.Status);
    }

        [Fact]
    public async Task Atualizar_DeveAlterarDadosDoChamadoExistente()
    {
        await using var conexao = new SqliteConnection("Data Source=:memory:");
        await conexao.OpenAsync();

        var opcoes = new DbContextOptionsBuilder<CscHelpdeskDbContext>()
            .UseSqlite(conexao)
            .Options;

        await using var contexto = new CscHelpdeskDbContext(opcoes);
        await contexto.Database.EnsureCreatedAsync();

        var chamado = new Chamado
        {
            Titulo = "Internet instavel",
            Descricao = "Conexao cai",
            Solicitante = "Phelipe",
            Prioridade = "Normal",
            Status = "Aberto"
        };

        contexto.Chamados.Add(chamado);
        await contexto.SaveChangesAsync();

        var controller = new ChamadosController(
            contexto,
            NullLogger<ChamadosController>.Instance);

        var dto = new AtualizarChamadoDto
        {
            Titulo = "Internet instavel no notebook",
            Descricao = "Conexao continua caindo",
            Solicitante = "Phelipe",
            Prioridade = "Alta",
            Status = "Em andamento"
        };

        var resultado = await controller.Atualizar(chamado.Id, dto);

        var resposta = Assert.IsType<OkObjectResult>(resultado);
        var atualizado = Assert.IsType<Chamado>(resposta.Value);

        Assert.Equal("Internet instavel no notebook", atualizado.Titulo);
        Assert.Equal("Alta", atualizado.Prioridade);
        Assert.Equal("Em andamento", atualizado.Status);
    }

        [Fact]
    public async Task Excluir_DeveRemoverChamadoExistente()
    {
        await using var conexao = new SqliteConnection("Data Source=:memory:");
        await conexao.OpenAsync();

        var opcoes = new DbContextOptionsBuilder<CscHelpdeskDbContext>()
            .UseSqlite(conexao)
            .Options;

        await using var contexto = new CscHelpdeskDbContext(opcoes);
        await contexto.Database.EnsureCreatedAsync();

        var chamado = new Chamado
        {
            Titulo = "Chamado para excluir",
            Descricao = "Descricao de teste",
            Solicitante = "Phelipe",
            Prioridade = "Normal",
            Status = "Aberto"
        };

        contexto.Chamados.Add(chamado);
        await contexto.SaveChangesAsync();

        var controller = new ChamadosController(
            contexto,
            NullLogger<ChamadosController>.Instance);

        var resultado = await controller.Excluir(chamado.Id);

        Assert.IsType<NoContentResult>(resultado);
        Assert.False(await contexto.Chamados.AnyAsync());
    }
}