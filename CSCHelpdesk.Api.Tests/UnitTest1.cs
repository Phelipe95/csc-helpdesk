using System.ComponentModel.DataAnnotations;
using CSCHelpdesk.Api.Dtos;
using Xunit;

namespace CSCHelpdesk.Api.Tests;

public class ChamadoDtoValidationTests
{
    [Theory]
    [InlineData("Baixa", true)]
    [InlineData("Normal", true)]
    [InlineData("Alta", true)]
    [InlineData("Urgente", true)]
    [InlineData("MuitoAlta", false)]
    public void Prioridade_Deve_Aceitar_Somente_Valores_Permitidos(
        string prioridade, 
        bool esperado)
    {
        var dto = new CriarChamadoDto
        {
            Titulo = "Teste",
            Descricao = "Descrição de teste",
            Solicitante = "Phelipe",
            Prioridade = prioridade
        };

        var resultados = new List<ValidationResult>();
        var contexto = new ValidationContext(dto);

        var valido = Validator.TryValidateObject(
            dto, 
            contexto, 
            resultados, 
            validateAllProperties: true);

        Assert.Equal(esperado, valido);
    }

        [Theory]
    [InlineData("Aberto", true)]
    [InlineData("Em andamento", true)]
    [InlineData("Resolvido", true)]
    [InlineData("Cancelado", true)]
    [InlineData("Pendente", false)]
    public void Status_Deve_Aceitar_Somente_Valores_Permitidos(
        string status,
        bool esperado)
    {
        var dto = new AtualizarChamadoDto
        {
            Titulo = "Teste",
            Descricao = "Descricao de teste",
            Solicitante = "Phelipe",
            Prioridade = "Normal",
            Status = status
        };

        var resultados = new List<ValidationResult>();
        var contexto = new ValidationContext(dto);

        var valido = Validator.TryValidateObject(
            dto,
            contexto,
            resultados,
            validateAllProperties: true);

        Assert.Equal(esperado, valido);
    }
}
