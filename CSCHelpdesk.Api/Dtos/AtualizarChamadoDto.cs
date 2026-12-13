using System.ComponentModel.DataAnnotations;

namespace CSCHelpdesk.Api.Dtos;

public class AtualizarChamadoDto
{
    [Required(ErrorMessage = "O título é obrigatório.")]
    [StringLength(120, ErrorMessage = "O título pode ter no máximo 120 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "A descrição é obrigatória.")]
    [StringLength(1000, ErrorMessage = "A descrição pode ter no máximo 1000 caracteres.")]
    public string Descricao { get; set; } = string.Empty;

    [Required(ErrorMessage = "O solicitante é obrigatório.")]
    [StringLength(100, ErrorMessage = "O solicitante pode ter no máximo 100 caracteres.")]
    public string Solicitante { get; set; } = string.Empty;

    [Required(ErrorMessage = "A prioridade é obrigatória.")]
    [StringLength(20)]
    public string Prioridade { get; set; } = string.Empty;

    [Required(ErrorMessage = "O status é obrigatório.")]
    [StringLength(30)]
    [RegularExpression(
        "^(Aberto|Em andamento|Resolvido|Cancelado)$",
        ErrorMessage = "O status deve ser Aberto, Em andamento, Resolvido ou Cancelado.")]
    public string Status { get; set; } = string.Empty;
}