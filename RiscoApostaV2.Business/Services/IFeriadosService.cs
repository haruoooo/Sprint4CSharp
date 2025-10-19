using RiscoApostaV2.Model.DTOs;

namespace RiscoApostaV2.Business.Services;

public interface IFeriadosService
{
    Task<IReadOnlyList<FeriadoDto>> ObterFeriadosAsync(int ano, string pais = "BR", CancellationToken ct = default);
}
