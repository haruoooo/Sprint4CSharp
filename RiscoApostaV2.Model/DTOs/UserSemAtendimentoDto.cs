namespace RiscoApostaV2.Model.DTOs;

public class UserSemAtendimentoDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = default!;
    public string? Email { get; set; }
    public DateTime? UltimoAtendimento { get; set; }
    public int DiasSemAtender { get; set; }
}
