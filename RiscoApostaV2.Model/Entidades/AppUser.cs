namespace RiscoApostaV2.Model.Entidades;

public class AppUser
{
    public int Id { get; set; }
    public string Nome { get; set; } = default!;
    public string? Email { get; set; }
    public DateTime DataCadastro { get; set; } = DateTime.UtcNow;

    public ICollection<AtendimentoConsulta> Atendimentos { get; set; } = new List<AtendimentoConsulta>();
    public ICollection<EventoRisco> EventosRisco { get; set; } = new List<EventoRisco>();
}
