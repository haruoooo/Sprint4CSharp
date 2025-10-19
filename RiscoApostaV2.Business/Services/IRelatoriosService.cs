using RiscoApostaV2.Model.DTOs;

namespace RiscoApostaV2.Business.Services;

public interface IRelatoriosService
{
    Task<IReadOnlyList<UserSemAtendimentoDto>> UsuariosSemAtendimentoAsync(int dias, CancellationToken ct = default);

    Task<IReadOnlyList<UserAltoRiscoDto>> UsuariosAltoRiscoAsync(
        int dias,
        int minEventos = 2,
        int maxAtendimentos = 0,
        int take = 20,
        CancellationToken ct = default);
}
