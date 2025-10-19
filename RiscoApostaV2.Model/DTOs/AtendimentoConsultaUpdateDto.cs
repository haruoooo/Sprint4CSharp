using System.ComponentModel.DataAnnotations;

namespace RiscoApostaV2.Model.DTOs;

public class AtendimentoConsultaUpdateDto
{
    [Required]
    public int Id { get; set; }

    [Required]
    public int AppUserId { get; set; }

    [Required]
    public DateTime DataHora { get; set; }

    [Required, MaxLength(120)]
    public string Profissional { get; set; } = default!;

    [MaxLength(2000)]
    public string? Observacoes { get; set; }
}
