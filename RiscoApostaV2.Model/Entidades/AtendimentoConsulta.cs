namespace RiscoApostaV2.Model.Entidades;

public class AtendimentoConsulta
{
    public int Id { get; set; }
    public int AppUserId { get; set; }
    public DateTime DataHora { get; set; }
    public string Profissional { get; set; } = default!;
    public string? Observacoes { get; set; }

    public AppUser AppUser { get; set; } = default!;
}
