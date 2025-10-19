namespace RiscoApostaV2.Model.Entidades;

public class EventoRisco
{
    public int Id { get; set; }
    public int AppUserId { get; set; }
    public string Tipo { get; set; } = default!;
    public DateTime DataHora { get; set; }
    public string? Descricao { get; set; }

    public AppUser AppUser { get; set; } = default!;
}
