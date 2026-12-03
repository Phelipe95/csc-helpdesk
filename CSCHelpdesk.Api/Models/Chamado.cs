using System.ComponentModel.DataAnnotations;

namespace CSCHelpdesk.Api.Models;

public class Chamado
{

    public int Id { get; set; }
    
    [Required(ErrorMessage = "O título é obrigatório.")]
    [StringLength(120, ErrorMessage = "O título pode ter no máximo 120 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "A descrição é obrigatória.")]
    [StringLength(1000, ErrorMessage = "A descrição pode ter no máximo 1000 caracteres.")]
    public string Descricao { get; set; } = string.Empty;

    [Required(ErrorMessage = "O solicitante é obrigatório.")]
    [StringLength(100, ErrorMessage = "O solicitante pode ter no máximo 100 caracteres.")]
    public string Solicitante { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string Prioridade { get; set; } = "Normal";

    [Required]
    [StringLength(30)]
    public string Status { get; set; } = "Aberto";

    public DateTime DataAbertura { get; set; } = DateTime.UtcNow;
}