namespace RiscoApostaV2.Model.DTOs;

public class UserAltoRiscoDto
{
    public int AppUserId { get; set; }
    public string Nome { get; set; } = default!;
    public int QtdEventosRisco { get; set; }
    public int QtdAtendimentos { get; set; }
    public int Severidade { get; set; } 
    public DateTime PeriodoInicio { get; set; }
    public DateTime PeriodoFim { get; set; }
}
